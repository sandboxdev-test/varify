using Microsoft.Extensions.Diagnostics.HealthChecks;
using Varify.Infrastructure.Persistence;

namespace Varify.Web.HealthChecks;

public class DatabaseHealthCheck(VarifyDbContext dbContext) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await dbContext.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy("Veritabanı bağlantısı sağlıklı.")
                : HealthCheckResult.Unhealthy("Veritabanına bağlanılamadı.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("Veritabanına bağlanılamadı.", exception);
        }
    }
}
