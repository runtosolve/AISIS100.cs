// ReSharper disable InconsistentNaming

using AISIS100.Reporting;
using static AISIS100.ChapterGShearWebCripplingTorsion;

namespace AISIS100.ChapterG;

/// <summary>
/// Logic shared by the web crippling methods of Section G5
/// </summary>
internal static class WebCrippling
{
    public static void CheckLimit(string table, string name, double ratio, double limit)
    {
        // The tolerance keeps rounding in the division from rejecting a ratio exactly at the limit.
        // Negated so that NaN is rejected too.
        if (!(ratio <= limit * (1 + 1e-9)))
        {
            throw new ArgumentException($"{name} ratio of {ratio} exceeds maximum value of {limit} for {table}.");
        }
    }

    public static void CheckSectionLimits(string table, double t, double N, double h, double maxNt, double maxNh)
    {
        CheckLimit(table, "h/t", h / t, 200.0);
        CheckLimit(table, "N/t", N / t, maxNt);
        CheckLimit(table, "N/h", N / h, maxNh);
    }

    public static (double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd) LookUp<TConditions>(
        Dictionary<(TConditions, LoadCases), WebCripplingParameters> rows,
        string table,
        TConditions conditions,
        LoadCases loadCases,
        double R,
        double t,
        Output? output)
    {
        if (!rows.TryGetValue((conditions, loadCases), out var row))
        {
            throw new ArgumentException($"{table} does not cover {conditions} with {loadCases}.");
        }

        CheckLimit(table, "R/t", R / t, row.RtRatio);

        row.AddToOutput(table, output);

        return row.ToTuple();
    }

    public static double AvailableStrength(
        (double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd) parameters,
        double t,
        double Fy,
        double theta,
        double R,
        double N,
        double h,
        string designMethod,
        Output? output)
    {
        var (C, Cr, Cn, Ch, Omegaw, PhiwLrfd, PhiwLsd) = parameters;

        var Pn = EqG5__1(C, t, Fy, theta, Cr, R, Cn, N, Ch, h, output);

        var safetyResistanceFactors = new Dictionary<string, double>
        {
            { "ASD", Omegaw },
            { "LRFD", PhiwLrfd },
            { "LSD", PhiwLsd }
        };

        return Core.CalculateAvailableStrength(Pn, designMethod, safetyResistanceFactors, output);
    }
}
