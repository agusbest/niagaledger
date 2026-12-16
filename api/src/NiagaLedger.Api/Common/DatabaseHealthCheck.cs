using Microsoft.Extensions.Diagnostics.HealthChecks;
using NiagaLedger.Api.Data;

namespace NiagaLedger.Api.Common;

public class DatabaseHealthCheck(AppDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default) =>
        await db.Database.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Database tidak dapat dihubungi.");
}
