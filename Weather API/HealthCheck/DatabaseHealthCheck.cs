using Microsoft.Extensions.Diagnostics.HealthChecks;
using Weather_API.DataAcceses;

namespace Weather_API.HealthCheck
{
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly AppDbContext _dbContext;

        public DatabaseHealthCheck(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var isHealthy = await _dbContext.Database
                .CanConnectAsync(cancellationToken);

            return isHealthy 
                ? HealthCheckResult.Healthy("Database is available") 
                : HealthCheckResult.Unhealthy("Database is unavailable");
        }
    }
}
