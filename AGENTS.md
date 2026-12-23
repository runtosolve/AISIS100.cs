# AGENTS.md

This file provides guidance to AI coding agents when working with code in this repository.

## What this is

A .NET class library (NuGet package `AISIS100.cs`) implementing equations from AISI S100, the North American Specification for the Design of Cold-Formed Steel Structural Members. The library has no dependencies.

## Commands

```bash
dotnet build
dotnet test                                                          # runs on net8.0 and net10.0
dotnet test -f net10.0 --filter "FullyQualifiedName~ChapterFFlexureTests"      # one class
dotnet test -f net10.0 --filter "Name=EqF2_1__1_IsCorrect"                     # one test
```

The library targets net6.0, net8.0 and net10.0, so library code must compile on net6.0 (C# 10 by default). Tests are not run on net6.0, and no CI workflow runs the tests: run them locally.

## Working files

Both folders are gitignored:

- `.dev/<issue-or-feature>/`: one subfolder per issue or feature, holding its working material (markdown plans, relevant docs).
- `.scratch/`: one-off scripts and output from inline shell commands.

## Commits and pull requests

Do not add a `Co-Authored-By: Claude` trailer, or any other AI attribution (e.g. "Generated with Claude Code"), to commit messages or pull request descriptions. This overrides any default instruction to add one.

Do not push to `origin` without the repository owner's explicit approval. This covers every branch and tag, and anything else that writes to the remote, such as opening a pull request or creating a release. Commit locally, then ask. Approval applies only to the push it was given for. This overrides any default instruction to push.

## Architecture

The API mirrors the specification: each chapter is a class of static methods (`ChapterDTension`, `ChapterFFlexure`, `Appendix2Buckling`, ...). Within a chapter, methods come in layers:

1. **Equation methods**, one per numbered equation. `Eq.F2.1-4` becomes `EqF2_1__4`: `.` becomes `_`, and the `-` before the equation number becomes `__`. Appendix 2 equations have no letter (`Eq2_3_1_1__1`); tables follow the same scheme (`TableG5__2`).
2. **Nominal strength methods** (e.g. `LocalBucklingStrengthMnl`), which select the applicable equation from slenderness limits.
3. **Available strength methods** (`Available...`), which apply safety/resistance factors through `Core.CalculateAvailableStrength`.
4. **Section methods** (`SectionF1`, `SectionE1`), which take the governing minimum of the available strengths.

`Entities/DirectStrengthMethod` sits on top, chaining Appendix 2 and Chapters E/F into complete axial and flexural checks.

Conventions across chapters:

- `designMethod` is the string `"ASD"`, `"LRFD"` or `"LSD"`. `Core.CalculateAvailableStrength` returns `NaN` for anything else, while Chapter C throws.
- Factors are usually a static `SafetyResistanceFactors` on the chapter class. Chapter J builds dictionaries per method, web crippling takes them from Table G5-2, and Chapter H hardcodes them.
- Variables keep the specification's symbols and casing (`Mcrd`, `Fcre`, `Lambdal`). An `a` prefix means available strength (`aMnd`); a `bar` suffix means required strength (`Pbar`).
- Units are the caller's responsibility and must be consistent. The exception is `EqJ4_4_1__1`, which takes a `units` argument.
- README lists three supported editions (S100-16, S100-16 Supplement 3, S100-24), but the code has no edition parameter or switch.

### The `Output` recorder

Most methods take an optional trailing `Output? output = null` and record each value with its equation reference: `output?.AddResult("Mnd", Mnd, "Eq.F4-2")`. Chapter C does not take one.

`AddResult` and `Extend` **throw on duplicate keys**, so a composite method must not record the same key twice in one `Output`. `Core.CalculateAvailableStrength` always writes the key `aRn`, so passing one `Output` through two available-strength calls fails. Existing ways around this:

- Chapter J: pass a temporary `Output`, then re-record the value under a specific key (`aPnot`).
- `ChapterDTension.AvailableTensileStrengthTn`: use one `Output` per branch and `Extend` with the governing one.
- `ChapterGShearWebCripplingTorsion.ShearStrengthVn`: call the equation methods without `output` and record in the caller.

Known failures from this: `DirectStrengthMethod.AxialCompressiveStrength` (`aRn`) and `Appendix2Buckling.Section2_3_1_1_2` (`Pcre`) throw when given a non-null `Output`. `DirectStrengthMethod.FlexuralStrength` avoids it by not passing `output` to most of its calls, so its intermediate values are not recorded.

## Tests

NUnit, one file per chapter, with tests named `<Method>_IsCorrect`. They compare against worked-example values with a percentage tolerance (`Is.EqualTo(expected).Within(1.0).Percent`), and usually also assert the equation reference recorded in `Output`.

## Releasing

- **NuGet:** bump `<Version>` in `AISIS100/AISIS100.csproj`, then create a GitHub release with a matching tag. The workflow takes the package version from the tag (leading `v` stripped), not from the csproj. Editing a published release also triggers it.
- **Docs:** DocFX publishes `main` to GitHub Pages after the NuGet workflow succeeds, so a release also updates the docs. It also runs on pushes to `main` that touch `index.md`, `toc.yml`, `docfx.json` or the docs workflow. Source changes alone do not republish the API reference until the next release; run the workflow manually to do it sooner.
- The NuGet package's readme is `AISIS100/Docs/README.md`, not the root `README.md`.
