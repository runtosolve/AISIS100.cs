// ReSharper disable InconsistentNaming

using AISIS100.Reporting;

namespace AISIS100.ChapterG;

/// <summary>
/// One row of the web crippling tables in Section G5
/// </summary>
internal record WebCripplingParameters(
    double C,
    double Cr,
    double Cn,
    double Ch,
    double Omegaw,
    double PhiwLrfd,
    double PhiwLsd,
    double RtRatio)
{
    public void AddToOutput(string table, Output? output)
    {
        output?.AddResult("C", C, table);
        output?.AddResult("Cr", Cr, table);
        output?.AddResult("Cn", Cn, table);
        output?.AddResult("Ch", Ch, table);
        output?.AddResult("Omegaw", Omegaw, table);
        output?.AddResult("PhiwLrfd", PhiwLrfd, table);
        output?.AddResult("PhiwLsd", PhiwLsd, table);
    }

    public (double C, double Cr, double Cn, double Ch, double Omegaw, double PhiwLrfd, double PhiwLsd) ToTuple()
    {
        return (C, Cr, Cn, Ch, Omegaw, PhiwLrfd, PhiwLsd);
    }
}
