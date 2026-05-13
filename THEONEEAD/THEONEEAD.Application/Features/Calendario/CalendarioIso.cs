using System.Globalization;

namespace THEONEEAD.Application.Features.Calendario;

internal static class CalendarioIso
{
    internal static DateTime ParaUtc(string iso8601)
    {
        var dt = DateTime.Parse(iso8601, null, DateTimeStyles.RoundtripKind);
        return dt.Kind switch
        {
            DateTimeKind.Utc => dt,
            DateTimeKind.Local => dt.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc)
        };
    }
}
