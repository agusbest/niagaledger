namespace NiagaLedger.Api.Common;

/// <summary>
/// "Today" for the business. The server may run in UTC, where the date is still
/// yesterday until 07:00 WIB.
/// </summary>
public class SiteClock(TimeProvider time, IConfiguration configuration)
{
    private readonly TimeZoneInfo _zone = TimeZoneInfo.FindSystemTimeZoneById(
        configuration["Site:TimeZone"] ?? "Asia/Jakarta");

    public DateTime UtcNow => time.GetUtcNow().UtcDateTime;

    public DateOnly Today =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(time.GetUtcNow(), _zone).DateTime);
}
