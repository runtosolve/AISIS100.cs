// ReSharper disable InconsistentNaming

using AISIS100.ChapterG;
using AISIS100.Entities;
using AISIS100.Reporting;

namespace AISIS100;

/// <summary>
/// Chapter G: Members in Shear, Web Crippling, and Torsion
/// </summary>
/// <remarks>
/// Units are the caller's responsibility and must be consistent.
/// </remarks>
public class ChapterGShearWebCripplingTorsion
{
    /// <summary>
    /// Safety and resistance factors for shear strength (Section G2)
    /// </summary>
    public static SafetyResistanceFactors SafetyResistanceFactorsForShear = new()
    {
        ASD = 1.67,
        LRFD = 0.90,
        LSD = 0.75,
    };

    /// <summary>
    /// Safety and resistance factors for compact bearing stiffeners (Section G7.1)
    /// </summary>
    public static SafetyResistanceFactors SafetyResistanceFactorsForBearingStiffeners = new()
    {
        ASD = 2.0,
        LRFD = 0.85,
        LSD = 0.80
    };

    /// <summary>
    /// Nominal shear strength of a web without transverse stiffeners, governed by yielding (Eq. G2.1-1)
    /// </summary>
    /// <remarks>
    /// Applies when the slenderness factor Lambdav is at most 0.587.
    /// </remarks>
    /// <param name="Vy">Yield shear force of cross-section</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Nominal shear strength Vn</returns>
    public static double EqG2_1__1(double Vy, Output? output = null)
    {
        var Vn = Vy;
        output?.AddResult("Vn", Vn, "Eq.G2.1-1");
        return Vn;
    }


    /// <summary>
    /// Nominal shear strength of a web without transverse stiffeners, governed by buckling (Eq. G2.1-2)
    /// </summary>
    /// <remarks>
    /// Applies when the slenderness factor Lambdav is greater than 0.587.
    /// </remarks>
    /// <param name="Vcr">Shear buckling force</param>
    /// <param name="Vy">Yield shear force of cross-section</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Nominal shear strength Vn</returns>
    public static double EqG2_1__2(double Vcr, double Vy, Output? output = null)
    {
        var Vn = (1 - 0.25 * Math.Pow(Vcr / Vy, 0.65)) * Math.Pow((Vcr / Vy), 0.65) * Vy;
        output?.AddResult("Vn", Vn, "Eq.G2.1-2");
        return Vn;
    }


    /// <summary>
    /// Slenderness factor for shear (Eq. G2.1-3)
    /// </summary>
    /// <param name="Vy">Yield shear force of cross-section</param>
    /// <param name="Vcr">Shear buckling force</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Slenderness factor Lambdav</returns>
    public static double EqG2_1__3(double Vy, double Vcr, Output? output = null)
    {
        var Lambdav = Math.Sqrt(Vy / Vcr);
        output?.AddResult("Lambdav", Lambdav, "Eq.G2.1-3");
        return Lambdav;
    }

    /// <summary>
    /// Yield shear force of cross-section (Eq. G2.1-4)
    /// </summary>
    /// <param name="Aw">Area of web</param>
    /// <param name="Fy">Design yield stress</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Yield shear force Vy</returns>
    public static double EqG2_1__4(double Aw, double Fy, Output? output = null)
    {
        var Vy = 0.6 * Aw * Fy;
        output?.AddResult("Vy", Vy, "Eq.G2.1-4");
        return Vy;
    }

    /// <summary>
    /// Area of web (Eq. G2.1-5)
    /// </summary>
    /// <param name="h">Depth of flat portion of web measured along plane of web</param>
    /// <param name="t">Web thickness</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Area of web Aw</returns>
    public static double EqG2_1__5(double h, double t, Output? output = null)
    {
        var Aw = h * t;
        output?.AddResult("Aw", Aw, "Eq.G2.1-5");
        return Aw;
    }

    /// <summary>
    /// Nominal shear strength of a flexural member without holes or transverse stiffeners in the web (Section G2.1)
    /// </summary>
    /// <remarks>
    /// Selects Eq. G2.1-1 or Eq. G2.1-2 from the slenderness factor. The shear buckling force is that of the flat web alone (Section G2.3).
    /// </remarks>
    /// <param name="Aw">Area of web</param>
    /// <param name="Fy">Design yield stress</param>
    /// <param name="E">Modulus of elasticity of steel</param>
    /// <param name="kv">Shear buckling coefficient, determined in accordance with Section G2.3</param>
    /// <param name="mu">Poisson's ratio of steel (0.30)</param>
    /// <param name="h">Depth of flat portion of web measured along plane of web</param>
    /// <param name="t">Web thickness</param>
    /// <param name="output">Optional recorder for the intermediate values</param>
    /// <returns>Nominal shear strength Vn</returns>
    public static double ShearStrengthVn(double Aw, double Fy, double E, double kv, double mu, double h, double t, Output? output = null)
    {
        var Vy = EqG2_1__4(Aw, Fy);
        output?.AddResult("Vy", Vy, "Eq.G2.1-4");

        var Fcr = EqG2_3__2(E, kv, mu, h, t);
        output?.AddResult("Fcr", Fcr, "Eq.G2.3-2");

        var Vcr = EqG2_3__1(Aw, Fcr);
        output?.AddResult("Vcr", Vcr, "Eq.G2.3-1");

        var Lambdav = EqG2_1__3(Vy, Vcr);
        output?.AddResult("Lambdav", Lambdav, "Eq.G2.1-3");

        double Vn;
        if (Lambdav <= 0.587)
        {
            Vn = EqG2_1__1(Vy);
            output?.AddResult("Vn", Vn, "Eq.G2.1-1");
            return Vn;
        }

        Vn = EqG2_1__2(Vcr, Vy);
        output?.AddResult("Vn", Vn, "Eq.G2.1-2");
        return Vn;
    }

    /// <summary>
    /// Available shear strength (Section G2)
    /// </summary>
    /// <remarks>
    /// Uses <see cref="SafetyResistanceFactorsForShear"/>.
    /// </remarks>
    /// <param name="Vn">Nominal shear strength</param>
    /// <param name="designMethod">"ASD", "LRFD" or "LSD"</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Available shear strength, or NaN if <paramref name="designMethod"/> is not recognized</returns>
    public static double AvailableShearStrengthVn(double Vn, string designMethod, Output? output = null)
    {
        var safetyResistanceFactors = SafetyResistanceFactorsForShear.ToDictionary();
        var aVn = Core.CalculateAvailableStrength(Vn, designMethod, safetyResistanceFactors, output);

        return aVn;
    }

    /// <summary>
    /// Shear buckling force of a web (Eq. G2.3-1)
    /// </summary>
    /// <param name="Aw">Area of web</param>
    /// <param name="Fcr">Elastic shear buckling stress</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Shear buckling force Vcr</returns>
    public static double EqG2_3__1(double Aw, double Fcr, Output? output = null)
    {
        var Vcr = Aw * Fcr;
        output?.AddResult("Vcr", Vcr, "Eq.G2.3-1");
        return Vcr;
    }

    /// <summary>
    /// Elastic shear buckling stress of a web (Eq. G2.3-2)
    /// </summary>
    /// <param name="E">Modulus of elasticity of steel</param>
    /// <param name="kv">Shear buckling coefficient, determined in accordance with Section G2.3</param>
    /// <param name="mu">Poisson's ratio of steel (0.30)</param>
    /// <param name="h">Depth of flat portion of web measured along plane of web</param>
    /// <param name="t">Web thickness</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Elastic shear buckling stress Fcr</returns>
    public static double EqG2_3__2(double E, double kv, double mu, double h, double t, Output? output = null)
    {
        var Fcr = (Math.Pow(Math.PI, 2.0) * E * kv) / (12 * (1 - Math.Pow(mu, 2.0)) * Math.Pow(h / t, 2.0));
        output?.AddResult("Fcr", Fcr, "Eq.G2.3-2");
        return Fcr;
    }

    /// <summary>
    /// Nominal web crippling strength of a web without holes, per web (Eq. G5-1)
    /// </summary>
    /// <remarks>
    /// The result is for one web: multiply by the number of webs at the cross-section for the total strength.
    /// </remarks>
    /// <param name="C">Coefficient from Tables G5-1 to G5-5</param>
    /// <param name="t">Web thickness</param>
    /// <param name="Fy">Design yield stress</param>
    /// <param name="theta">Angle between plane of web and plane of bearing surface, in degrees (45 to 90)</param>
    /// <param name="Cr">Inside bend radius coefficient from Tables G5-1 to G5-5</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="Cn">Bearing length coefficient from Tables G5-1 to G5-5</param>
    /// <param name="N">Bearing length, 3/4 in. (19 mm) minimum</param>
    /// <param name="Ch">Web slenderness coefficient from Tables G5-1 to G5-5</param>
    /// <param name="h">Flat dimension of web measured in plane of web</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Nominal web crippling strength Pn, per web</returns>
    public static double EqG5__1(
        double C,
        double t,
        double Fy,
        double theta,
        double Cr,
        double R,
        double Cn,
        double N,
        double Ch,
        double h,
        Output? output = null)

    {
        var Pn = C * Math.Pow(t, 2.0) * Fy * Math.Sin(theta * (2 * Math.PI) / 360.0) * (1 - Cr * Math.Sqrt(R / t)) *
                 (1 + Cn * Math.Sqrt(N / t)) * (1 - Ch * Math.Sqrt(h / t));
        output?.AddResult("Pn", Pn, "Eq.G5-1");
        return Pn;
    }

    /// <summary>
    /// Nominal strength of a compact bearing stiffener, governed by yielding of the web and stiffener area (Eq. G7.1-1)
    /// </summary>
    /// <remarks>
    /// Section G7.1 takes the smaller of this value and the axial strength from Section E3.1 with Ae replaced by Ab.
    /// </remarks>
    /// <param name="Fwy">Lower value of the yield stress of the beam web and that of the stiffener section</param>
    /// <param name="Ac">Bearing area: web area plus stiffener area (Eq. G7.1-2 or G7.1-3)</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Nominal strength Pn of bearing stiffener</returns>
    public static double EqG7_1__1(double Fwy, double Ac, Output? output = null)
    {
        var Pn = Fwy * Ac;
        output?.AddResult("Pn", Pn, "Eq.G7.1-1");
        return Pn;
    }

    /// <summary>
    /// Area Ac of web and stiffener used with the yield stress in Eq. G7.1-1, for a bearing stiffener at an interior support or under a concentrated load (Eq. G7.1-2)
    /// </summary>
    /// <param name="t">Base steel thickness of beam web</param>
    /// <param name="As">Cross-sectional area of bearing stiffener</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Area Ac</returns>
    public static double EqG7_1__2(double t, double As, Output? output = null)
    {
        var Ac = 18 * t * t + As;
        output?.AddResult("Ac", Ac, "Eq.G7.1-2");
        return Ac;
    }

    /// <summary>
    /// Area Ac of web and stiffener used with the yield stress in Eq. G7.1-1, for a bearing stiffener at an end support (Eq. G7.1-3)
    /// </summary>
    /// <remarks>
    /// The specification gives 10t<sup>2</sup> + As. This method currently computes 18t<sup>2</sup> + As, which overestimates the area.
    /// </remarks>
    /// <param name="t">Base steel thickness of beam web</param>
    /// <param name="As">Cross-sectional area of bearing stiffener</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Area Ac</returns>
    public static double EqG7_1__3(double t, double As, Output? output = null)
    {
        var Ac = 18 * t * t + As;
        output?.AddResult("Ac", Ac, "Eq.G7.1-3");
        return Ac;
    }

    /// <summary>
    /// Area Ab of web and stiffener used in place of Ae when evaluating Section E3.1, for a bearing stiffener at an interior support or under a concentrated load (Eq. G7.1-4)
    /// </summary>
    /// <param name="t">Base steel thickness of beam web</param>
    /// <param name="b1">Effective width of web (Eq. G7.1-6)</param>
    /// <param name="As">Cross-sectional area of bearing stiffener</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Area Ab</returns>
    public static double EqG7_1__4(double t, double b1, double As, Output? output = null)
    {
        var Ab = b1 * t + As;
        output?.AddResult("Ab", Ab, "Eq.G7.1-4");
        return Ab;
    }

    /// <summary>
    /// Area Ab of web and stiffener used in place of Ae when evaluating Section E3.1, for a bearing stiffener at an end support (Eq. G7.1-5)
    /// </summary>
    /// <param name="t">Base steel thickness of beam web</param>
    /// <param name="b2">Effective width of web (Eq. G7.1-7)</param>
    /// <param name="As">Cross-sectional area of bearing stiffener</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Area Ab</returns>
    public static double EqG7_1__5(double t, double b2, double As, Output? output = null)
    {
        var Ab = b2 * t + As;
        output?.AddResult("Ab", Ab, "Eq.G7.1-5");
        return Ab;
    }

    /// <summary>
    /// Effective width b1, for a bearing stiffener at an interior support or under a concentrated load (Eq. G7.1-6)
    /// </summary>
    /// <remarks>
    /// Limited to 25t.
    /// </remarks>
    /// <param name="t">Base steel thickness of beam web</param>
    /// <param name="Lst">Length of bearing stiffener</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Effective width b1</returns>
    public static double EqG7_1__6(double t, double Lst, Output? output = null)
    {
        var b1 = Math.Min(25 * t * (0.0024 * Lst / t + 0.72), 25 * t);
        output?.AddResult("b1", b1, "Eq.G7.1-6");
        return b1;
    }

    /// <summary>
    /// Effective width b2, for a bearing stiffener at an end support (Eq. G7.1-7)
    /// </summary>
    /// <remarks>
    /// Limited to 12t.
    /// </remarks>
    /// <param name="t">Base steel thickness of beam web</param>
    /// <param name="Lst">Length of bearing stiffener</param>
    /// <param name="output">Optional recorder for the result and its equation reference</param>
    /// <returns>Effective width b2</returns>
    public static double EqG7_1__7(double t, double Lst, Output? output = null)
    {
        var b2 = Math.Min(12 * t * (0.0044 * Lst / t + 0.83), 12 * t);
        output?.AddResult("b2", b2, "Eq.G7.1-7");
        return b2;
    }

    /// <summary>
    /// Web crippling coefficients, safety factor and resistance factors for built-up sections (I-beams made from two channels back-to-back), per web (Table G5-1)
    /// </summary>
    /// <param name="supportAndFlangeConditions">Support fastening and flange stiffening</param>
    /// <param name="loadCases">Load case. Table G5-1 covers two-flange loading only for unfastened sections with stiffened or partially stiffened flanges.</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="t">Web thickness</param>
    /// <param name="output">Optional recorder for the table values</param>
    /// <returns>Coefficients C, Cr, Cn and Ch, safety factor Omegaw (ASD), and resistance factors PhiwLrfd (LRFD) and PhiwLsd (LSD)</returns>
    /// <exception cref="ArgumentException">The table does not cover the selected conditions, or R/t exceeds its limit</exception>
    public static (double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd) TableG5__1(
        SupportAndFlangeConditions supportAndFlangeConditions,
        LoadCases loadCases,
        double R,
        double t,
        Output? output = null)
    {
        return WebCrippling.LookUp(WebCripplingTables.TableG5__1, "TABLE G5-1", supportAndFlangeConditions, loadCases, R, t, output);
    }

    /// <summary>
    /// Web crippling coefficients, safety factor and resistance factors for single web channels and C-sections, per web (Table G5-2)
    /// </summary>
    /// <remarks>
    /// The R/t limit of 5 for unfastened sections with stiffened or partially stiffened flanges under end one-flange loading is not enforced.
    /// </remarks>
    /// <param name="supportAndFlangeConditions">Support fastening and flange stiffening</param>
    /// <param name="loadCases">Load case</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="t">Web thickness</param>
    /// <param name="output">Optional recorder for the table values</param>
    /// <returns>Coefficients C, Cr, Cn and Ch, safety factor Omegaw (ASD), and resistance factors PhiwLrfd (LRFD) and PhiwLsd (LSD). All are NaN if the table has no matching row.</returns>
    /// <exception cref="Exception">R/t exceeds its limit</exception>
    public static (double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd) TableG5__2(
        SupportAndFlangeConditions supportAndFlangeConditions,
        LoadCases loadCases,
        double R,
        double t,
        Output? output = null)
    {
        if (!WebCripplingTables.TableG5__2.TryGetValue((supportAndFlangeConditions, loadCases), out var row))
        {
            return (Double.NaN, Double.NaN, Double.NaN, Double.NaN, Double.NaN, Double.NaN, Double.NaN);
        }

        var RtRatio = R / t;
        if (RtRatio > row.RtRatio && row.RtRatio != 0)
        {
            throw new Exception($"R/t ratio of {RtRatio} exceeds maximum value of {row.RtRatio} for the selected conditions in Table G5-2.");
        }

        row.AddToOutput("TABLE G5-2", output);

        return row.ToTuple();
    }

    /// <summary>
    /// Web crippling coefficients, safety factor and resistance factors for single web Z-sections, per web (Table G5-3)
    /// </summary>
    /// <param name="supportAndFlangeConditions">Support fastening and flange stiffening</param>
    /// <param name="loadCases">Load case</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="t">Web thickness</param>
    /// <param name="output">Optional recorder for the table values</param>
    /// <returns>Coefficients C, Cr, Cn and Ch, safety factor Omegaw (ASD), and resistance factors PhiwLrfd (LRFD) and PhiwLsd (LSD)</returns>
    /// <exception cref="ArgumentException">The table does not cover the selected conditions, or R/t exceeds its limit</exception>
    public static (double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd) TableG5__3(
        SupportAndFlangeConditions supportAndFlangeConditions,
        LoadCases loadCases,
        double R,
        double t,
        Output? output = null)
    {
        return WebCrippling.LookUp(WebCripplingTables.TableG5__3, "TABLE G5-3", supportAndFlangeConditions, loadCases, R, t, output);
    }

    /// <summary>
    /// Web crippling coefficients, safety factor and resistance factors for single hat sections, per web (Table G5-4)
    /// </summary>
    /// <param name="supportConditions">Support fastening</param>
    /// <param name="loadCases">Load case. Table G5-4 does not cover two-flange loading of unfastened hat sections.</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="t">Web thickness</param>
    /// <param name="output">Optional recorder for the table values</param>
    /// <returns>Coefficients C, Cr, Cn and Ch, safety factor Omegaw (ASD), and resistance factors PhiwLrfd (LRFD) and PhiwLsd (LSD)</returns>
    /// <exception cref="ArgumentException">The table does not cover the selected conditions, or R/t exceeds its limit</exception>
    public static (double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd) TableG5__4(
        SupportConditions supportConditions,
        LoadCases loadCases,
        double R,
        double t,
        Output? output = null)
    {
        return WebCrippling.LookUp(WebCripplingTables.TableG5__4, "TABLE G5-4", supportConditions, loadCases, R, t, output);
    }

    /// <summary>
    /// Web crippling coefficients, safety factor and resistance factors for multi-web deck sections, per web (Table G5-5)
    /// </summary>
    /// <param name="supportConditions">Support fastening</param>
    /// <param name="loadCases">Load case</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="t">Web thickness</param>
    /// <param name="output">Optional recorder for the table values</param>
    /// <returns>Coefficients C, Cr, Cn and Ch, safety factor Omegaw (ASD), and resistance factors PhiwLrfd (LRFD) and PhiwLsd (LSD)</returns>
    /// <exception cref="ArgumentException">The table does not cover the selected conditions, or R/t exceeds its limit</exception>
    public static (double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd) TableG5__5(
        SupportConditions supportConditions,
        LoadCases loadCases,
        double R,
        double t,
        Output? output = null)
    {
        return WebCrippling.LookUp(WebCripplingTables.TableG5__5, "TABLE G5-5", supportConditions, loadCases, R, t, output);
    }

    /// <summary>
    /// Deprecated. Covers single web channels and C-sections only, despite its general name.
    /// </summary>
    /// <remarks>
    /// Use <see cref="AvailableCSectionWebCripplingStrengthPn"/>, which takes the same arguments and gives the same result,
    /// or the method named for the section type in question.
    /// </remarks>
    /// <param name="t">Web thickness</param>
    /// <param name="Fy">Design yield stress</param>
    /// <param name="theta">Angle between plane of web and plane of bearing surface, in degrees. Table G5-2 requires 90.</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="N">Bearing length, 3/4 in. (19 mm) minimum</param>
    /// <param name="h">Flat dimension of web measured in plane of web</param>
    /// <param name="supportAndFlangeConditions">Support fastening and flange stiffening</param>
    /// <param name="loadCases">Load case</param>
    /// <param name="designMethod">"ASD", "LRFD" or "LSD"</param>
    /// <param name="output">Optional recorder for the intermediate values</param>
    /// <returns>Available web crippling strength per web, or NaN if <paramref name="designMethod"/> is not recognized</returns>
    /// <exception cref="Exception">R/t exceeds the limit in Table G5-2</exception>
    [Obsolete("Covers channels and C-sections only. Use AvailableCSectionWebCripplingStrengthPn (same arguments and result), or the method named for your section type.")]
    public static double AvailableWebCripplingStrengthPn(
        double t,
        double Fy,
        double theta,
        double R,
        double N,
        double h,
        SupportAndFlangeConditions supportAndFlangeConditions,
        LoadCases loadCases,
        string designMethod,
        Output? output = null)
    {
        return AvailableCSectionWebCripplingStrengthPn(
            t, Fy, theta, R, N, h, supportAndFlangeConditions, loadCases, designMethod, output);
    }

    /// <summary>
    /// Available web crippling strength of a single web channel or C-section, per web (Eq. G5-1 with Table G5-2)
    /// </summary>
    /// <remarks>
    /// The result is for one web: multiply by the number of webs at the cross-section for the total strength.
    /// Of the limits for Table G5-2, only R/t is checked. The limits on h/t, N/t, N/h, theta and section depth,
    /// and the minimum bearing length of 3/4 in. (19 mm), are the caller's responsibility.
    /// </remarks>
    /// <param name="t">Web thickness</param>
    /// <param name="Fy">Design yield stress</param>
    /// <param name="theta">Angle between plane of web and plane of bearing surface, in degrees. Table G5-2 requires 90.</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="N">Bearing length, 3/4 in. (19 mm) minimum</param>
    /// <param name="h">Flat dimension of web measured in plane of web</param>
    /// <param name="supportAndFlangeConditions">Support fastening and flange stiffening</param>
    /// <param name="loadCases">Load case</param>
    /// <param name="designMethod">"ASD", "LRFD" or "LSD"</param>
    /// <param name="output">Optional recorder for the intermediate values</param>
    /// <returns>Available web crippling strength per web, or NaN if <paramref name="designMethod"/> is not recognized</returns>
    /// <exception cref="Exception">R/t exceeds the limit in Table G5-2</exception>
    public static double AvailableCSectionWebCripplingStrengthPn(
        double t,
        double Fy,
        double theta,
        double R,
        double N,
        double h,
        SupportAndFlangeConditions supportAndFlangeConditions,
        LoadCases loadCases,
        string designMethod,
        Output? output = null)
    {
        var parameters = TableG5__2(supportAndFlangeConditions, loadCases, R, t, output);

        return WebCrippling.AvailableStrength(parameters, t, Fy, theta, R, N, h, designMethod, output);
    }

    /// <summary>
    /// Available web crippling strength of a built-up section (I-beam made from two channels back-to-back), per web (Eq. G5-1 with Table G5-1)
    /// </summary>
    /// <remarks>
    /// The result is for one web: multiply by the number of webs at the cross-section for the total strength.
    /// Webs are taken as perpendicular to the bearing surface (theta = 90 degrees), as Table G5-1 requires.
    /// The minimum bearing length of 3/4 in. (19 mm) depends on units and is not checked here.
    /// </remarks>
    /// <param name="t">Web thickness</param>
    /// <param name="Fy">Design yield stress</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="N">Bearing length, 3/4 in. (19 mm) minimum</param>
    /// <param name="h">Flat dimension of web measured in plane of web</param>
    /// <param name="supportAndFlangeConditions">Support fastening and flange stiffening</param>
    /// <param name="loadCases">Load case. Table G5-1 covers two-flange loading only for unfastened sections with stiffened or partially stiffened flanges.</param>
    /// <param name="designMethod">"ASD", "LRFD" or "LSD"</param>
    /// <param name="output">Optional recorder for the intermediate values</param>
    /// <returns>Available web crippling strength per web, or NaN if <paramref name="designMethod"/> is not recognized</returns>
    /// <exception cref="ArgumentException">The section or load case is outside the limits of Table G5-1</exception>
    public static double AvailableBuiltUpSectionWebCripplingStrengthPn(
        double t,
        double Fy,
        double R,
        double N,
        double h,
        SupportAndFlangeConditions supportAndFlangeConditions,
        LoadCases loadCases,
        string designMethod,
        Output? output = null)
    {
        WebCrippling.CheckSectionLimits("TABLE G5-1", t, N, h, maxNt: 210.0, maxNh: 1.0);

        var parameters = TableG5__1(supportAndFlangeConditions, loadCases, R, t, output);

        return WebCrippling.AvailableStrength(parameters, t, Fy, 90.0, R, N, h, designMethod, output);
    }

    /// <summary>
    /// Available web crippling strength of a single web Z-section, per web (Eq. G5-1 with Table G5-3)
    /// </summary>
    /// <remarks>
    /// The result is for one web: multiply by the number of webs at the cross-section for the total strength.
    /// For interior two-flange loading, the bearing edge must be at least 2.5h from the end of the member when flanges are
    /// fastened to the support, or 1.5h when unfastened. This is not checked here.
    /// Webs are taken as perpendicular to the bearing surface (theta = 90 degrees), as Table G5-3 requires.
    /// The minimum bearing length of 3/4 in. (19 mm) depends on units and is not checked here.
    /// </remarks>
    /// <param name="t">Web thickness</param>
    /// <param name="Fy">Design yield stress</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="N">Bearing length, 3/4 in. (19 mm) minimum</param>
    /// <param name="h">Flat dimension of web measured in plane of web</param>
    /// <param name="supportAndFlangeConditions">Support fastening and flange stiffening</param>
    /// <param name="loadCases">Load case</param>
    /// <param name="designMethod">"ASD", "LRFD" or "LSD"</param>
    /// <param name="output">Optional recorder for the intermediate values</param>
    /// <returns>Available web crippling strength per web, or NaN if <paramref name="designMethod"/> is not recognized</returns>
    /// <exception cref="ArgumentException">The section or load case is outside the limits of Table G5-3</exception>
    public static double AvailableZSectionWebCripplingStrengthPn(
        double t,
        double Fy,
        double R,
        double N,
        double h,
        SupportAndFlangeConditions supportAndFlangeConditions,
        LoadCases loadCases,
        string designMethod,
        Output? output = null)
    {
        WebCrippling.CheckSectionLimits("TABLE G5-3", t, N, h, maxNt: 210.0, maxNh: 2.0);

        var parameters = TableG5__3(supportAndFlangeConditions, loadCases, R, t, output);

        return WebCrippling.AvailableStrength(parameters, t, Fy, 90.0, R, N, h, designMethod, output);
    }

    /// <summary>
    /// Available web crippling strength of a single hat section, per web (Eq. G5-1 with Table G5-4)
    /// </summary>
    /// <remarks>
    /// The result is for one web: multiply by the number of webs at the cross-section for the total strength.
    /// Webs are taken as perpendicular to the bearing surface (theta = 90 degrees), as Table G5-4 requires.
    /// The minimum bearing length of 3/4 in. (19 mm) depends on units and is not checked here.
    /// </remarks>
    /// <param name="t">Web thickness</param>
    /// <param name="Fy">Design yield stress</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="N">Bearing length, 3/4 in. (19 mm) minimum</param>
    /// <param name="h">Flat dimension of web measured in plane of web</param>
    /// <param name="supportConditions">Support fastening</param>
    /// <param name="loadCases">Load case. Table G5-4 does not cover two-flange loading of unfastened hat sections.</param>
    /// <param name="designMethod">"ASD", "LRFD" or "LSD"</param>
    /// <param name="output">Optional recorder for the intermediate values</param>
    /// <returns>Available web crippling strength per web, or NaN if <paramref name="designMethod"/> is not recognized</returns>
    /// <exception cref="ArgumentException">The section or load case is outside the limits of Table G5-4</exception>
    public static double AvailableHatWebCripplingStrengthPn(
        double t,
        double Fy,
        double R,
        double N,
        double h,
        SupportConditions supportConditions,
        LoadCases loadCases,
        string designMethod,
        Output? output = null)
    {
        WebCrippling.CheckSectionLimits("TABLE G5-4", t, N, h, maxNt: 200.0, maxNh: 2.0);

        var parameters = TableG5__4(supportConditions, loadCases, R, t, output);

        return WebCrippling.AvailableStrength(parameters, t, Fy, 90.0, R, N, h, designMethod, output);
    }

    /// <summary>
    /// Available web crippling strength of a multi-web deck section, per web (Eq. G5-1 with Table G5-5)
    /// </summary>
    /// <remarks>
    /// The result is for one web: multiply by the number of webs at the cross-section for the total strength.
    /// Deck sections with support fasteners spaced more than 18 in. (460 mm) apart are considered unfastened.
    /// The minimum bearing length of 3/4 in. (19 mm) depends on units and is not checked here.
    /// </remarks>
    /// <param name="t">Web thickness</param>
    /// <param name="Fy">Design yield stress</param>
    /// <param name="theta">Angle between plane of web and plane of bearing surface, 45 to 90 degrees</param>
    /// <param name="R">Inside bend radius</param>
    /// <param name="N">Bearing length, 3/4 in. (19 mm) minimum</param>
    /// <param name="h">Flat dimension of web measured in plane of web</param>
    /// <param name="supportConditions">Support fastening</param>
    /// <param name="loadCases">Load case</param>
    /// <param name="designMethod">"ASD", "LRFD" or "LSD"</param>
    /// <param name="output">Optional recorder for the intermediate values</param>
    /// <returns>Available web crippling strength per web, or NaN if <paramref name="designMethod"/> is not recognized</returns>
    /// <exception cref="ArgumentException">The section or load case is outside the limits of Table G5-5</exception>
    public static double AvailableMultiWebDeckWebCripplingStrengthPn(
        double t,
        double Fy,
        double theta,
        double R,
        double N,
        double h,
        SupportConditions supportConditions,
        LoadCases loadCases,
        string designMethod,
        Output? output = null)
    {
        WebCrippling.CheckSectionLimits("TABLE G5-5", t, N, h, maxNt: 210.0, maxNh: 3.0);

        if (!(theta >= 45.0 && theta <= 90.0))
        {
            throw new ArgumentException($"theta of {theta} degrees is outside the range of 45 to 90 degrees for TABLE G5-5.");
        }

        var parameters = TableG5__5(supportConditions, loadCases, R, t, output);

        return WebCrippling.AvailableStrength(parameters, t, Fy, theta, R, N, h, designMethod, output);
    }

    /// <summary>
    /// Support fastening and flange stiffening, for built-up sections, C-sections and Z-sections (Tables G5-1 to G5-3)
    /// </summary>
    public enum SupportAndFlangeConditions
    {
        /// <summary>
        /// Fastened to support, with stiffened or partially stiffened flanges
        /// </summary>
        FastenedToSupport,
        /// <summary>
        /// Unfastened, with stiffened or partially stiffened flanges
        /// </summary>
        UnfastenedStiffenedOrPartiallyStiffenedFlanges,
        /// <summary>
        /// Unfastened, with unstiffened flanges
        /// </summary>
        UnfastenedUnstiffenedFlanges,
    }

    /// <summary>
    /// Support fastening, for single hat sections and multi-web deck sections (Tables G5-4 and G5-5)
    /// </summary>
    public enum SupportConditions
    {
        /// <summary>
        /// Fastened to support
        /// </summary>
        FastenedToSupport,
        /// <summary>
        /// Not fastened to support
        /// </summary>
        Unfastened,
    }

    /// <summary>
    /// Web crippling load cases (Section G5)
    /// </summary>
    /// <remarks>
    /// One-flange or two-flange depends on the clear distance between the bearing edges of adjacent opposite concentrated loads or reactions.
    /// End or interior depends on the distance from the edge of the bearing to the end of the member.
    /// </remarks>
    public enum LoadCases
    {
        /// <summary>
        /// One-flange loading or reaction (clear distance of at least 1.5h) at the end of the member (at most 1.5h from its end)
        /// </summary>
        OneFlangeLoadingOrReactionEnd,
        /// <summary>
        /// One-flange loading or reaction (clear distance of at least 1.5h) at the interior of the member (more than 1.5h from its end)
        /// </summary>
        OneFlangeLoadingOrReactionInterior,
        /// <summary>
        /// Two-flange loading or reaction (clear distance less than 1.5h) at the end of the member (at most 1.5h from its end)
        /// </summary>
        TwoFlangeLoadingOrReactionEnd,
        /// <summary>
        /// Two-flange loading or reaction (clear distance less than 1.5h) at the interior of the member (more than 1.5h from its end)
        /// </summary>
        TwoFlangeLoadingOrReactionInterior,
    }
}