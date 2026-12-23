// ReSharper disable InconsistentNaming

using static AISIS100.ChapterGShearWebCripplingTorsion;

namespace AISIS100.ChapterG;

/// <summary>
/// Coefficients, factors and R/t limits from the web crippling tables in Section G5
/// </summary>
internal static class WebCripplingTables
{
    // Table G5-1 has no rows for two-flange loading of sections fastened to the support or with unstiffened flanges.
    public static readonly Dictionary<(SupportAndFlangeConditions, LoadCases), WebCripplingParameters> TableG5__1 = new()
    {
        [(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 10.0, Cr: 0.14, Cn: 0.28, Ch: 0.001, Omegaw: 2.00, PhiwLrfd: 0.75, PhiwLsd: 0.60, RtRatio: 5.0),
        [(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 20.5, Cr: 0.17, Cn: 0.11, Ch: 0.001, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 5.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 10.0, Cr: 0.14, Cn: 0.28, Ch: 0.001, Omegaw: 2.00, PhiwLrfd: 0.75, PhiwLsd: 0.60, RtRatio: 5.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 20.5, Cr: 0.17, Cn: 0.11, Ch: 0.001, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 3.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd)] =
            new(C: 15.5, Cr: 0.09, Cn: 0.08, Ch: 0.04, Omegaw: 2.00, PhiwLrfd: 0.75, PhiwLsd: 0.65, RtRatio: 3.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior)] =
            new(C: 36.0, Cr: 0.14, Cn: 0.08, Ch: 0.04, Omegaw: 2.00, PhiwLrfd: 0.75, PhiwLsd: 0.65, RtRatio: 3.0),
        [(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 10.0, Cr: 0.14, Cn: 0.28, Ch: 0.001, Omegaw: 2.00, PhiwLrfd: 0.75, PhiwLsd: 0.60, RtRatio: 5.0),
        [(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 20.5, Cr: 0.17, Cn: 0.11, Ch: 0.001, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 3.0),
    };

    // An RtRatio of 0 means no R/t limit is enforced.
    public static readonly Dictionary<(SupportAndFlangeConditions, LoadCases), WebCripplingParameters> TableG5__2 = new()
    {
        [(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 4.0, Cr: 0.14, Cn: 0.35, Ch: 0.02, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 9.0),
        [(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 13.0, Cr: 0.23, Cn: 0.14, Ch: 0.01, Omegaw: 1.65, PhiwLrfd: 0.90, PhiwLsd: 0.80, RtRatio: 5.0),
        [(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd)] =
            new(C: 7.5, Cr: 0.08, Cn: 0.12, Ch: 0.048, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 12.0),
        [(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionInterior)] =
            new(C: 20.0, Cr: 0.10, Cn: 0.08, Ch: 0.031, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 12.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 4.0, Cr: 0.14, Cn: 0.35, Ch: 0.02, Omegaw: 1.85, PhiwLrfd: 0.80, PhiwLsd: 0.70, RtRatio: 0.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 13.0, Cr: 0.23, Cn: 0.14, Ch: 0.01, Omegaw: 1.65, PhiwLrfd: 0.90, PhiwLsd: 0.80, RtRatio: 5.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd)] =
            new(C: 13.0, Cr: 0.32, Cn: 0.05, Ch: 0.04, Omegaw: 1.65, PhiwLrfd: 0.90, PhiwLsd: 0.80, RtRatio: 3.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior)] =
            new(C: 24.0, Cr: 0.52, Cn: 0.15, Ch: 0.001, Omegaw: 1.90, PhiwLrfd: 0.80, PhiwLsd: 0.65, RtRatio: 3.0),
        [(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 4.0, Cr: 0.40, Cn: 0.60, Ch: 0.03, Omegaw: 1.80, PhiwLrfd: 0.85, PhiwLsd: 0.70, RtRatio: 2.0),
        [(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 13.0, Cr: 0.32, Cn: 0.10, Ch: 0.01, Omegaw: 1.80, PhiwLrfd: 0.85, PhiwLsd: 0.70, RtRatio: 1.0),
        [(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd)] =
            new(C: 2.0, Cr: 0.11, Cn: 0.37, Ch: 0.01, Omegaw: 2.00, PhiwLrfd: 0.75, PhiwLsd: 0.65, RtRatio: 1.0),
        [(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior)] =
            new(C: 13.0, Cr: 0.47, Cn: 0.25, Ch: 0.04, Omegaw: 1.90, PhiwLrfd: 0.80, PhiwLsd: 0.65, RtRatio: 1.0),
    };

    public static readonly Dictionary<(SupportAndFlangeConditions, LoadCases), WebCripplingParameters> TableG5__3 = new()
    {
        [(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 4.0, Cr: 0.14, Cn: 0.35, Ch: 0.02, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 9.0),
        [(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 13.0, Cr: 0.23, Cn: 0.14, Ch: 0.01, Omegaw: 1.65, PhiwLrfd: 0.90, PhiwLsd: 0.80, RtRatio: 5.5),
        [(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd)] =
            new(C: 9.0, Cr: 0.05, Cn: 0.16, Ch: 0.052, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 12.0),
        [(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionInterior)] =
            new(C: 24.0, Cr: 0.07, Cn: 0.07, Ch: 0.04, Omegaw: 1.85, PhiwLrfd: 0.80, PhiwLsd: 0.70, RtRatio: 12.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 5.0, Cr: 0.09, Cn: 0.02, Ch: 0.001, Omegaw: 1.80, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 5.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 13.0, Cr: 0.23, Cn: 0.14, Ch: 0.01, Omegaw: 1.65, PhiwLrfd: 0.90, PhiwLsd: 0.80, RtRatio: 5.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd)] =
            new(C: 13.0, Cr: 0.32, Cn: 0.05, Ch: 0.04, Omegaw: 1.65, PhiwLrfd: 0.90, PhiwLsd: 0.80, RtRatio: 3.0),
        [(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior)] =
            new(C: 24.0, Cr: 0.52, Cn: 0.15, Ch: 0.001, Omegaw: 1.90, PhiwLrfd: 0.80, PhiwLsd: 0.65, RtRatio: 3.0),
        [(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 4.0, Cr: 0.40, Cn: 0.60, Ch: 0.03, Omegaw: 1.80, PhiwLrfd: 0.85, PhiwLsd: 0.70, RtRatio: 2.0),
        [(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 13.0, Cr: 0.32, Cn: 0.10, Ch: 0.01, Omegaw: 1.80, PhiwLrfd: 0.85, PhiwLsd: 0.70, RtRatio: 1.0),
        [(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd)] =
            new(C: 2.0, Cr: 0.11, Cn: 0.37, Ch: 0.01, Omegaw: 2.00, PhiwLrfd: 0.75, PhiwLsd: 0.65, RtRatio: 1.0),
        [(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior)] =
            new(C: 13.0, Cr: 0.47, Cn: 0.25, Ch: 0.04, Omegaw: 1.90, PhiwLrfd: 0.80, PhiwLsd: 0.65, RtRatio: 1.0),
    };

    // Table G5-4 has no rows for unfastened two-flange loading.
    public static readonly Dictionary<(SupportConditions, LoadCases), WebCripplingParameters> TableG5__4 = new()
    {
        [(SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 4.0, Cr: 0.25, Cn: 0.68, Ch: 0.04, Omegaw: 2.00, PhiwLrfd: 0.75, PhiwLsd: 0.65, RtRatio: 5.0),
        [(SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 17.0, Cr: 0.13, Cn: 0.13, Ch: 0.04, Omegaw: 1.80, PhiwLrfd: 0.85, PhiwLsd: 0.70, RtRatio: 10.0),
        [(SupportConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd)] =
            new(C: 9.0, Cr: 0.10, Cn: 0.07, Ch: 0.03, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 10.0),
        [(SupportConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionInterior)] =
            new(C: 10.0, Cr: 0.14, Cn: 0.22, Ch: 0.02, Omegaw: 1.80, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 10.0),
        [(SupportConditions.Unfastened, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 4.0, Cr: 0.25, Cn: 0.68, Ch: 0.04, Omegaw: 2.00, PhiwLrfd: 0.75, PhiwLsd: 0.65, RtRatio: 5.0),
        [(SupportConditions.Unfastened, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 17.0, Cr: 0.13, Cn: 0.13, Ch: 0.04, Omegaw: 1.80, PhiwLrfd: 0.85, PhiwLsd: 0.70, RtRatio: 10.0),
    };

    public static readonly Dictionary<(SupportConditions, LoadCases), WebCripplingParameters> TableG5__5 = new()
    {
        [(SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 4.0, Cr: 0.04, Cn: 0.25, Ch: 0.025, Omegaw: 1.70, PhiwLrfd: 0.90, PhiwLsd: 0.80, RtRatio: 20.0),
        [(SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 8.0, Cr: 0.10, Cn: 0.17, Ch: 0.004, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 20.0),
        [(SupportConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd)] =
            new(C: 9.0, Cr: 0.12, Cn: 0.14, Ch: 0.040, Omegaw: 1.80, PhiwLrfd: 0.85, PhiwLsd: 0.70, RtRatio: 10.0),
        [(SupportConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionInterior)] =
            new(C: 10.0, Cr: 0.11, Cn: 0.21, Ch: 0.020, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 10.0),
        [(SupportConditions.Unfastened, LoadCases.OneFlangeLoadingOrReactionEnd)] =
            new(C: 3.0, Cr: 0.04, Cn: 0.29, Ch: 0.028, Omegaw: 2.45, PhiwLrfd: 0.60, PhiwLsd: 0.50, RtRatio: 20.0),
        [(SupportConditions.Unfastened, LoadCases.OneFlangeLoadingOrReactionInterior)] =
            new(C: 8.0, Cr: 0.10, Cn: 0.17, Ch: 0.004, Omegaw: 1.75, PhiwLrfd: 0.85, PhiwLsd: 0.75, RtRatio: 20.0),
        [(SupportConditions.Unfastened, LoadCases.TwoFlangeLoadingOrReactionEnd)] =
            new(C: 6.0, Cr: 0.16, Cn: 0.15, Ch: 0.050, Omegaw: 1.65, PhiwLrfd: 0.90, PhiwLsd: 0.80, RtRatio: 5.0),
        [(SupportConditions.Unfastened, LoadCases.TwoFlangeLoadingOrReactionInterior)] =
            new(C: 17.0, Cr: 0.10, Cn: 0.10, Ch: 0.046, Omegaw: 1.65, PhiwLrfd: 0.90, PhiwLsd: 0.80, RtRatio: 5.0),
    };
}
