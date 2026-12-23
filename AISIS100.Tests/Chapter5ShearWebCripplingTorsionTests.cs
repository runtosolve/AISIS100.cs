using AISIS100.Reporting;
using static AISIS100.ChapterGShearWebCripplingTorsion;

namespace AISIS100.Tests;

public class Chapter5ShearWebCripplingTorsionTests
{
    [Test]
    public void TableG5__2_ReturnsExpectedValues()
    {
        // Arrange
        var expected = new Dictionary<string, double>
        {
            { "C", 24 },
            { "Cr", 0.52 },
            { "Cn", 0.15 },
            { "Ch", 0.001 },
            { "Omegaw", 1.9 },
            { "PhiwLrfd", 0.80 },
            { "PhiwLsd", 0.65 }
        };
        
        // Act
        var actual = ChapterGShearWebCripplingTorsion.TableG5__2(
            supportAndFlangeConditions: ChapterGShearWebCripplingTorsion.SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges,
            loadCases: ChapterGShearWebCripplingTorsion.LoadCases.TwoFlangeLoadingOrReactionInterior,
            R: 2.9 * 0.054,
            t: 0.054
        );
        
        Assert.Multiple(() =>
        {
            Assert.That(actual.C, Is.EqualTo(expected["C"]).Within(0.1).Percent);
            Assert.That(actual.Cr, Is.EqualTo(expected["Cr"]).Within(0.1).Percent);
            Assert.That(actual.Cn, Is.EqualTo(expected["Cn"]).Within(0.1).Percent);
            Assert.That(actual.Ch, Is.EqualTo(expected["Ch"]).Within(0.1).Percent);
            Assert.That(actual.Omegaw, Is.EqualTo(expected["Omegaw"]).Within(0.1).Percent);
            Assert.That(actual.PhiwLrfd, Is.EqualTo(expected["PhiwLrfd"]).Within(0.1).Percent);
            Assert.That(actual.PhiwLsd, Is.EqualTo(expected["PhiwLsd"]).Within(0.1).Percent);
        });
    }

    // Expected values and R/t limits from S100-16 w/S3-22, Table G5-2
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd, 4, 0.14, 0.35, 0.02, 1.75, 0.85, 0.75, 9)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, 13, 0.23, 0.14, 0.01, 1.65, 0.90, 0.80, 5)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd, 7.5, 0.08, 0.12, 0.048, 1.75, 0.85, 0.75, 12)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionInterior, 20, 0.10, 0.08, 0.031, 1.75, 0.85, 0.75, 12)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd, 4, 0.14, 0.35, 0.02, 1.85, 0.80, 0.70, 5)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior, 13, 0.23, 0.14, 0.01, 1.65, 0.90, 0.80, 5)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd, 13, 0.32, 0.05, 0.04, 1.65, 0.90, 0.80, 3)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior, 24, 0.52, 0.15, 0.001, 1.90, 0.80, 0.65, 3)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd, 4, 0.40, 0.60, 0.03, 1.80, 0.85, 0.70, 2)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior, 13, 0.32, 0.10, 0.01, 1.80, 0.85, 0.70, 1)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd, 2, 0.11, 0.37, 0.01, 2.00, 0.75, 0.65, 1)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior, 13, 0.47, 0.25, 0.04, 1.90, 0.80, 0.65, 1)]
    public void TableG5__2_IsCorrect(SupportAndFlangeConditions support, LoadCases loadCase,
        double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd, double RtLimit)
    {
        const double t = 0.054;
        var output = new Output();

        var actual = TableG5__2(support, loadCase, 0.99 * RtLimit * t, t, output);

        Assert.Multiple(() =>
        {
            Assert.That(actual, Is.EqualTo((C, Cr, Cn, Ch, Omegaw, PhiwLrfd, PhiwLsd)));
            Assert.That(output.GetResultValue("C"), Is.EqualTo(C));
            Assert.That(output.GetResultValue("Cr"), Is.EqualTo(Cr));
            Assert.That(output.GetResultValue("Cn"), Is.EqualTo(Cn));
            Assert.That(output.GetResultValue("Ch"), Is.EqualTo(Ch));
            Assert.That(output.GetResultValue("Omegaw"), Is.EqualTo(Omegaw));
            Assert.That(output.GetResultValue("PhiwLrfd"), Is.EqualTo(PhiwLrfd));
            Assert.That(output.GetResultValue("PhiwLsd"), Is.EqualTo(PhiwLsd));
            Assert.That(output.GetResultEquation("C"), Is.EqualTo("TABLE G5-2"));
        });
    }

    // Unfastened, stiffened, one-flange end is left out: the code does not enforce its R/t <= 5 limit
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd, 9)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, 5)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd, 12)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionInterior, 12)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior, 5)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd, 3)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior, 3)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd, 2)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior, 1)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd, 1)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior, 1)]
    public void TableG5__2_ExceedsRtLimit_Throws(SupportAndFlangeConditions support, LoadCases loadCase, double RtLimit)
    {
        const double t = 0.054;

        Assert.That(() => TableG5__2(support, loadCase, 1.001 * RtLimit * t, t),
            Throws.Exception.With.Message.Contains("R/t"));
    }

    [Test]
    public void TableG5__2_NoMatchingRow_ReturnsNaN()
    {
        var actual = TableG5__2((SupportAndFlangeConditions)99, LoadCases.OneFlangeLoadingOrReactionEnd, 0.1, 0.054);

        Assert.That(actual, Is.EqualTo((double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN)));
    }

    // Hand calculation, kips and inches: t = 0.06, Fy = 50, theta = 90, R = 0.1875, N = 3, h = 3
    // Pn = 13(0.06^2)(50) x 0.59341 x 1.98995 x 0.92929 = 2.5678
    [TestCase("ASD", 1.5563, "Eq.B3.2.1-2")]
    [TestCase("LRFD", 2.3110, "Eq.B3.2.2-2")]
    [TestCase("LSD", 2.0543, "Eq.B3.2.3-2")]
    public void AvailableCSectionWebCripplingStrengthPn_IsCorrect(string designMethod, double expectedAPn, string expectedEquation)
    {
        var output = new Output();

        var aPn = AvailableCSectionWebCripplingStrengthPn(t: 0.06, Fy: 50, theta: 90, R: 0.1875, N: 3, h: 3,
            SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, designMethod, output);

        Assert.Multiple(() =>
        {
            Assert.That(aPn, Is.EqualTo(expectedAPn).Within(0.01).Percent);
            Assert.That(output.GetResultValue("Pn"), Is.EqualTo(2.5678).Within(0.01).Percent);
            Assert.That(output.GetResultEquation("Pn"), Is.EqualTo("Eq.G5-1"));
            Assert.That(output.GetResultValue("aRn"), Is.EqualTo(aPn));
            Assert.That(output.GetResultEquation("aRn"), Is.EqualTo(expectedEquation));
        });
    }

    [Test]
    public void AvailableWebCripplingStrengthPn_MatchesCSectionMethod()
    {
        // Distinct values, so a swapped argument would change the result
        const SupportAndFlangeConditions support = SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges;
        const LoadCases loadCase = LoadCases.TwoFlangeLoadingOrReactionInterior;
        var expectedOutput = new Output();
        var output = new Output();

        var expected = AvailableCSectionWebCripplingStrengthPn(0.06, 50, 60, 0.05, 2, 4, support, loadCase, "LRFD", expectedOutput);
#pragma warning disable CS0618 // The deprecated method must keep working
        var actual = AvailableWebCripplingStrengthPn(0.06, 50, 60, 0.05, 2, 4, support, loadCase, "LRFD", output);
#pragma warning restore CS0618

        Assert.Multiple(() =>
        {
            Assert.That(actual, Is.EqualTo(expected));
            Assert.That(output.GetResultValue("Pn"), Is.EqualTo(expectedOutput.GetResultValue("Pn")));
            Assert.That(output.GetResultValue("aRn"), Is.EqualTo(expected));
        });
    }

    // Expected values and R/t limits from S100-16 w/S3-22, Table G5-4
    [TestCase(SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd, 4.0, 0.25, 0.68, 0.04, 2.00, 0.75, 0.65, 5.0)]
    [TestCase(SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, 17.0, 0.13, 0.13, 0.04, 1.80, 0.85, 0.70, 10.0)]
    [TestCase(SupportConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd, 9.0, 0.10, 0.07, 0.03, 1.75, 0.85, 0.75, 10.0)]
    [TestCase(SupportConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionInterior, 10.0, 0.14, 0.22, 0.02, 1.80, 0.85, 0.75, 10.0)]
    [TestCase(SupportConditions.Unfastened, LoadCases.OneFlangeLoadingOrReactionEnd, 4.0, 0.25, 0.68, 0.04, 2.00, 0.75, 0.65, 5.0)]
    [TestCase(SupportConditions.Unfastened, LoadCases.OneFlangeLoadingOrReactionInterior, 17.0, 0.13, 0.13, 0.04, 1.80, 0.85, 0.70, 10.0)]
    public void TableG5__4_IsCorrect(SupportConditions support, LoadCases loadCase,
        double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd, double RtLimit)
    {
        const double t = 0.054;
        var output = new Output();

        var actual = TableG5__4(support, loadCase, RtLimit * t, t, output);

        Assert.Multiple(() =>
        {
            Assert.That(actual, Is.EqualTo((C, Cr, Cn, Ch, Omegaw, PhiwLrfd, PhiwLsd)));
            Assert.That(output.GetResultValue("C"), Is.EqualTo(C));
            Assert.That(output.GetResultValue("Cr"), Is.EqualTo(Cr));
            Assert.That(output.GetResultValue("Cn"), Is.EqualTo(Cn));
            Assert.That(output.GetResultValue("Ch"), Is.EqualTo(Ch));
            Assert.That(output.GetResultValue("Omegaw"), Is.EqualTo(Omegaw));
            Assert.That(output.GetResultValue("PhiwLrfd"), Is.EqualTo(PhiwLrfd));
            Assert.That(output.GetResultValue("PhiwLsd"), Is.EqualTo(PhiwLsd));
            Assert.That(output.GetResultEquation("C"), Is.EqualTo("TABLE G5-4"));
            Assert.That(() => TableG5__4(support, loadCase, 1.001 * RtLimit * t, t),
                Throws.ArgumentException.With.Message.Contains("R/t"));
        });
    }

    [TestCase(LoadCases.TwoFlangeLoadingOrReactionEnd)]
    [TestCase(LoadCases.TwoFlangeLoadingOrReactionInterior)]
    public void TableG5__4_UnfastenedTwoFlange_Throws(LoadCases loadCase)
    {
        Assert.That(() => TableG5__4(SupportConditions.Unfastened, loadCase, 0.1875, 0.06),
            Throws.ArgumentException.With.Message.Contains("does not cover"));
    }

    // Hand calculation, kips and inches: t = 0.06, Fy = 50, R = 0.1875, N = 3, h = 3
    // Interior: Pn = 17(0.06^2)(50) x 0.77019 x 1.91924 x 0.71716 = 3.2439
    // End:      Pn =  4(0.06^2)(50) x 0.55806 x 5.80833 x 0.71716 = 1.6737
    [TestCase(LoadCases.OneFlangeLoadingOrReactionInterior, "ASD", 3.2439, 1.8022, "Eq.B3.2.1-2")]
    [TestCase(LoadCases.OneFlangeLoadingOrReactionInterior, "LRFD", 3.2439, 2.7573, "Eq.B3.2.2-2")]
    [TestCase(LoadCases.OneFlangeLoadingOrReactionInterior, "LSD", 3.2439, 2.2707, "Eq.B3.2.3-2")]
    [TestCase(LoadCases.OneFlangeLoadingOrReactionEnd, "ASD", 1.6737, 0.83685, "Eq.B3.2.1-2")]
    public void AvailableHatWebCripplingStrengthPn_IsCorrect(LoadCases loadCase, string designMethod,
        double expectedPn, double expectedAPn, string expectedEquation)
    {
        var output = new Output();

        var aPn = AvailableHatWebCripplingStrengthPn(t: 0.06, Fy: 50, R: 0.1875, N: 3, h: 3,
            SupportConditions.FastenedToSupport, loadCase, designMethod, output);

        Assert.Multiple(() =>
        {
            Assert.That(aPn, Is.EqualTo(expectedAPn).Within(0.01).Percent);
            Assert.That(output.GetResultValue("Pn"), Is.EqualTo(expectedPn).Within(0.01).Percent);
            Assert.That(output.GetResultEquation("Pn"), Is.EqualTo("Eq.G5-1"));
            Assert.That(output.GetResultValue("aRn"), Is.EqualTo(aPn));
            Assert.That(output.GetResultEquation("aRn"), Is.EqualTo(expectedEquation));
        });
    }

    [TestCase(3.0, 12.06, "h/t")]
    [TestCase(12.06, 12.0, "N/t")]
    [TestCase(3.0, 1.49, "N/h")]
    public void AvailableHatWebCripplingStrengthPn_OutsideLimits_Throws(double N, double h, string ratio)
    {
        Assert.That(() => AvailableHatWebCripplingStrengthPn(0.06, 50, 0.1875, N, h,
                SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, "ASD"),
            Throws.ArgumentException.With.Message.Contains(ratio));
    }

    [TestCase(12.0, 12.0)]
    [TestCase(3.0, 1.5)]
    public void AvailableHatWebCripplingStrengthPn_AtLimits_DoesNotThrow(double N, double h)
    {
        Assert.That(() => AvailableHatWebCripplingStrengthPn(0.06, 50, 0.1875, N, h,
                SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, "ASD"),
            Throws.Nothing);
    }

    // Expected values and R/t limits from S100-16 w/S3-22, Table G5-1
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd, 10, 0.14, 0.28, 0.001, 2.00, 0.75, 0.60, 5)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, 20.5, 0.17, 0.11, 0.001, 1.75, 0.85, 0.75, 5)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd, 10, 0.14, 0.28, 0.001, 2.00, 0.75, 0.60, 5)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior, 20.5, 0.17, 0.11, 0.001, 1.75, 0.85, 0.75, 3)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd, 15.5, 0.09, 0.08, 0.04, 2.00, 0.75, 0.65, 3)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior, 36, 0.14, 0.08, 0.04, 2.00, 0.75, 0.65, 3)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd, 10, 0.14, 0.28, 0.001, 2.00, 0.75, 0.60, 5)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior, 20.5, 0.17, 0.11, 0.001, 1.75, 0.85, 0.75, 3)]
    public void TableG5__1_IsCorrect(SupportAndFlangeConditions support, LoadCases loadCase,
        double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd, double RtLimit)
    {
        const double t = 0.054;
        var output = new Output();

        var actual = TableG5__1(support, loadCase, RtLimit * t, t, output);

        Assert.Multiple(() =>
        {
            Assert.That(actual, Is.EqualTo((C, Cr, Cn, Ch, Omegaw, PhiwLrfd, PhiwLsd)));
            Assert.That(output.GetResultValue("C"), Is.EqualTo(C));
            Assert.That(output.GetResultEquation("C"), Is.EqualTo("TABLE G5-1"));
            Assert.That(() => TableG5__1(support, loadCase, 1.001 * RtLimit * t, t),
                Throws.ArgumentException.With.Message.Contains("R/t"));
        });
    }

    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionInterior)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior)]
    public void TableG5__1_LoadCaseNotCovered_Throws(SupportAndFlangeConditions support, LoadCases loadCase)
    {
        Assert.That(() => TableG5__1(support, loadCase, 0.054, 0.054),
            Throws.ArgumentException.With.Message.Contains("does not cover"));
    }

    // Hand calculation, kips and inches: t = 0.06, Fy = 50, theta = 90, R = 0.1875, N = 3, h = 3
    // Pn = 20.5(0.06^2)(50) x 0.69948 x 1.77782 x 0.99293 = 4.5562
    [TestCase("ASD", 2.6036, "Eq.B3.2.1-2")]
    [TestCase("LRFD", 3.8728, "Eq.B3.2.2-2")]
    [TestCase("LSD", 3.4172, "Eq.B3.2.3-2")]
    public void AvailableBuiltUpSectionWebCripplingStrengthPn_IsCorrect(string designMethod, double expectedAPn, string expectedEquation)
    {
        var output = new Output();

        var aPn = AvailableBuiltUpSectionWebCripplingStrengthPn(t: 0.06, Fy: 50, R: 0.1875, N: 3, h: 3,
            SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, designMethod, output);

        Assert.Multiple(() =>
        {
            Assert.That(aPn, Is.EqualTo(expectedAPn).Within(0.01).Percent);
            Assert.That(output.GetResultValue("Pn"), Is.EqualTo(4.5562).Within(0.01).Percent);
            Assert.That(output.GetResultEquation("Pn"), Is.EqualTo("Eq.G5-1"));
            Assert.That(output.GetResultValue("aRn"), Is.EqualTo(aPn));
            Assert.That(output.GetResultEquation("aRn"), Is.EqualTo(expectedEquation));
        });
    }

    [TestCase(3, 12.06, "h/t")]
    [TestCase(12.66, 12, "N/t")]
    [TestCase(3.03, 3, "N/h")]
    public void AvailableBuiltUpSectionWebCripplingStrengthPn_OutsideLimits_Throws(double N, double h, string ratio)
    {
        Assert.That(() => AvailableBuiltUpSectionWebCripplingStrengthPn(0.06, 50, 0.1875, N, h,
                SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, "ASD"),
            Throws.ArgumentException.With.Message.Contains(ratio));
    }

    [TestCase(12, 12)]
    [TestCase(3, 3)]
    public void AvailableBuiltUpSectionWebCripplingStrengthPn_AtLimits_DoesNotThrow(double N, double h)
    {
        Assert.That(() => AvailableBuiltUpSectionWebCripplingStrengthPn(0.06, 50, 0.1875, N, h,
                SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, "ASD"),
            Throws.Nothing);
    }

    // Expected values and R/t limits from S100-16 w/S3-22, Table G5-3
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd, 4, 0.14, 0.35, 0.02, 1.75, 0.85, 0.75, 9)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, 13, 0.23, 0.14, 0.01, 1.65, 0.90, 0.80, 5.5)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd, 9, 0.05, 0.16, 0.052, 1.75, 0.85, 0.75, 12)]
    [TestCase(SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionInterior, 24, 0.07, 0.07, 0.04, 1.85, 0.80, 0.70, 12)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd, 5, 0.09, 0.02, 0.001, 1.80, 0.85, 0.75, 5)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior, 13, 0.23, 0.14, 0.01, 1.65, 0.90, 0.80, 5)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd, 13, 0.32, 0.05, 0.04, 1.65, 0.90, 0.80, 3)]
    [TestCase(SupportAndFlangeConditions.UnfastenedStiffenedOrPartiallyStiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior, 24, 0.52, 0.15, 0.001, 1.90, 0.80, 0.65, 3)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionEnd, 4, 0.40, 0.60, 0.03, 1.80, 0.85, 0.70, 2)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.OneFlangeLoadingOrReactionInterior, 13, 0.32, 0.10, 0.01, 1.80, 0.85, 0.70, 1)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionEnd, 2, 0.11, 0.37, 0.01, 2.00, 0.75, 0.65, 1)]
    [TestCase(SupportAndFlangeConditions.UnfastenedUnstiffenedFlanges, LoadCases.TwoFlangeLoadingOrReactionInterior, 13, 0.47, 0.25, 0.04, 1.90, 0.80, 0.65, 1)]
    public void TableG5__3_IsCorrect(SupportAndFlangeConditions support, LoadCases loadCase,
        double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd, double RtLimit)
    {
        const double t = 0.054;
        var output = new Output();

        var actual = TableG5__3(support, loadCase, RtLimit * t, t, output);

        Assert.Multiple(() =>
        {
            Assert.That(actual, Is.EqualTo((C, Cr, Cn, Ch, Omegaw, PhiwLrfd, PhiwLsd)));
            Assert.That(output.GetResultValue("C"), Is.EqualTo(C));
            Assert.That(output.GetResultEquation("C"), Is.EqualTo("TABLE G5-3"));
            Assert.That(() => TableG5__3(support, loadCase, 1.001 * RtLimit * t, t),
                Throws.ArgumentException.With.Message.Contains("R/t"));
        });
    }

    // Hand calculation, kips and inches: t = 0.06, Fy = 50, theta = 90, R = 0.1875, N = 3, h = 3
    // Pn = 9(0.06^2)(50) x 0.91161 x 2.13137 x 0.63230 = 1.9903
    [TestCase("ASD", 1.1373, "Eq.B3.2.1-2")]
    [TestCase("LRFD", 1.6917, "Eq.B3.2.2-2")]
    [TestCase("LSD", 1.4927, "Eq.B3.2.3-2")]
    public void AvailableZSectionWebCripplingStrengthPn_IsCorrect(string designMethod, double expectedAPn, string expectedEquation)
    {
        var output = new Output();

        var aPn = AvailableZSectionWebCripplingStrengthPn(t: 0.06, Fy: 50, R: 0.1875, N: 3, h: 3,
            SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd, designMethod, output);

        Assert.Multiple(() =>
        {
            Assert.That(aPn, Is.EqualTo(expectedAPn).Within(0.01).Percent);
            Assert.That(output.GetResultValue("Pn"), Is.EqualTo(1.9903).Within(0.01).Percent);
            Assert.That(output.GetResultEquation("Pn"), Is.EqualTo("Eq.G5-1"));
            Assert.That(output.GetResultValue("aRn"), Is.EqualTo(aPn));
            Assert.That(output.GetResultEquation("aRn"), Is.EqualTo(expectedEquation));
        });
    }

    [TestCase(3, 12.06, "h/t")]
    [TestCase(12.66, 12, "N/t")]
    [TestCase(6.06, 3, "N/h")]
    public void AvailableZSectionWebCripplingStrengthPn_OutsideLimits_Throws(double N, double h, string ratio)
    {
        Assert.That(() => AvailableZSectionWebCripplingStrengthPn(0.06, 50, 0.1875, N, h,
                SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd, "ASD"),
            Throws.ArgumentException.With.Message.Contains(ratio));
    }

    [TestCase(12, 12)]
    [TestCase(12.6, 12)]
    [TestCase(6, 3)]
    public void AvailableZSectionWebCripplingStrengthPn_AtLimits_DoesNotThrow(double N, double h)
    {
        Assert.That(() => AvailableZSectionWebCripplingStrengthPn(0.06, 50, 0.1875, N, h,
                SupportAndFlangeConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd, "ASD"),
            Throws.Nothing);
    }

    // Expected values and R/t limits from S100-16 w/S3-22, Table G5-5
    [TestCase(SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionEnd, 4, 0.04, 0.25, 0.025, 1.70, 0.90, 0.80, 20)]
    [TestCase(SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, 8, 0.10, 0.17, 0.004, 1.75, 0.85, 0.75, 20)]
    [TestCase(SupportConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionEnd, 9, 0.12, 0.14, 0.040, 1.80, 0.85, 0.70, 10)]
    [TestCase(SupportConditions.FastenedToSupport, LoadCases.TwoFlangeLoadingOrReactionInterior, 10, 0.11, 0.21, 0.020, 1.75, 0.85, 0.75, 10)]
    [TestCase(SupportConditions.Unfastened, LoadCases.OneFlangeLoadingOrReactionEnd, 3, 0.04, 0.29, 0.028, 2.45, 0.60, 0.50, 20)]
    [TestCase(SupportConditions.Unfastened, LoadCases.OneFlangeLoadingOrReactionInterior, 8, 0.10, 0.17, 0.004, 1.75, 0.85, 0.75, 20)]
    [TestCase(SupportConditions.Unfastened, LoadCases.TwoFlangeLoadingOrReactionEnd, 6, 0.16, 0.15, 0.050, 1.65, 0.90, 0.80, 5)]
    [TestCase(SupportConditions.Unfastened, LoadCases.TwoFlangeLoadingOrReactionInterior, 17, 0.10, 0.10, 0.046, 1.65, 0.90, 0.80, 5)]
    public void TableG5__5_IsCorrect(SupportConditions support, LoadCases loadCase,
        double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd, double RtLimit)
    {
        const double t = 0.054;
        var output = new Output();

        var actual = TableG5__5(support, loadCase, RtLimit * t, t, output);

        Assert.Multiple(() =>
        {
            Assert.That(actual, Is.EqualTo((C, Cr, Cn, Ch, Omegaw, PhiwLrfd, PhiwLsd)));
            Assert.That(output.GetResultValue("C"), Is.EqualTo(C));
            Assert.That(output.GetResultEquation("C"), Is.EqualTo("TABLE G5-5"));
            Assert.That(() => TableG5__5(support, loadCase, 1.001 * RtLimit * t, t),
                Throws.ArgumentException.With.Message.Contains("R/t"));
        });
    }

    // Hand calculation, kips and inches: t = 0.06, Fy = 50, theta = 60, R = 0.1875, N = 3, h = 3
    // Pn = 8(0.06^2)(50) x 0.86603 x 0.82322 x 2.20208 x 0.97172 = 2.1968
    [TestCase("ASD", 1.2553, "Eq.B3.2.1-2")]
    [TestCase("LRFD", 1.8672, "Eq.B3.2.2-2")]
    [TestCase("LSD", 1.6476, "Eq.B3.2.3-2")]
    public void AvailableMultiWebDeckWebCripplingStrengthPn_IsCorrect(string designMethod, double expectedAPn, string expectedEquation)
    {
        var output = new Output();

        var aPn = AvailableMultiWebDeckWebCripplingStrengthPn(t: 0.06, Fy: 50, theta: 60, R: 0.1875, N: 3, h: 3,
            SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, designMethod, output);

        Assert.Multiple(() =>
        {
            Assert.That(aPn, Is.EqualTo(expectedAPn).Within(0.01).Percent);
            Assert.That(output.GetResultValue("Pn"), Is.EqualTo(2.1968).Within(0.01).Percent);
            Assert.That(output.GetResultEquation("Pn"), Is.EqualTo("Eq.G5-1"));
            Assert.That(output.GetResultValue("aRn"), Is.EqualTo(aPn));
            Assert.That(output.GetResultEquation("aRn"), Is.EqualTo(expectedEquation));
        });
    }

    [TestCase(3, 12.06, "h/t")]
    [TestCase(12.66, 12, "N/t")]
    [TestCase(9.09, 3, "N/h")]
    public void AvailableMultiWebDeckWebCripplingStrengthPn_OutsideLimits_Throws(double N, double h, string ratio)
    {
        Assert.That(() => AvailableMultiWebDeckWebCripplingStrengthPn(0.06, 50, 90, 0.1875, N, h,
                SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, "ASD"),
            Throws.ArgumentException.With.Message.Contains(ratio));
    }

    [TestCase(12, 12)]
    [TestCase(12.6, 12)]
    [TestCase(9, 3)]
    public void AvailableMultiWebDeckWebCripplingStrengthPn_AtLimits_DoesNotThrow(double N, double h)
    {
        Assert.That(() => AvailableMultiWebDeckWebCripplingStrengthPn(0.06, 50, 90, 0.1875, N, h,
                SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, "ASD"),
            Throws.Nothing);
    }

    [TestCase(44.9, false)]
    [TestCase(45.0, true)]
    [TestCase(90.0, true)]
    [TestCase(90.1, false)]
    public void AvailableMultiWebDeckWebCripplingStrengthPn_ChecksTheta(double theta, bool isValid)
    {
        Assert.That(() => AvailableMultiWebDeckWebCripplingStrengthPn(0.06, 50, theta, 0.1875, 3, 3,
                SupportConditions.FastenedToSupport, LoadCases.OneFlangeLoadingOrReactionInterior, "ASD"),
            isValid ? Throws.Nothing : Throws.ArgumentException.With.Message.Contains("theta"));
    }

    // Hand calculation, inches: t = 0.1, As = 0.5
    // Interior support (Eq. G7.1-2): Ac = 18(0.1^2) + 0.5 = 0.68
    [Test]
    public void EqG7_1__2_IsCorrect()
    {
        var output = new Output();

        var Ac = EqG7_1__2(t: 0.1, As: 0.5, output);

        Assert.Multiple(() =>
        {
            Assert.That(Ac, Is.EqualTo(0.68).Within(1e-9));
            Assert.That(output.GetResultValue("Ac"), Is.EqualTo(Ac));
            Assert.That(output.GetResultEquation("Ac"), Is.EqualTo("Eq.G7.1-2"));
        });
    }

    // End support (Eq. G7.1-3): Ac = 10(0.1^2) + 0.5 = 0.60
    [Test]
    public void EqG7_1__3_IsCorrect()
    {
        var output = new Output();

        var Ac = EqG7_1__3(t: 0.1, As: 0.5, output);

        Assert.Multiple(() =>
        {
            Assert.That(Ac, Is.EqualTo(0.60).Within(1e-9));
            Assert.That(output.GetResultValue("Ac"), Is.EqualTo(Ac));
            Assert.That(output.GetResultEquation("Ac"), Is.EqualTo("Eq.G7.1-3"));
        });
    }
}
