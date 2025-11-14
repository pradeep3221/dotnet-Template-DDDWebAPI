using Microsoft.Extensions.DependencyInjection;

namespace Orders.API.Startup.HealthChecks {
    public static class HealthChecksConfig {
        public static void AddHealthChecks(IServiceCollection services) {
            services.AddHealthChecks()
                .AddSqlServer("YourConnectionString")
                .AddRedis("localhost")
                .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());
        }
    }
}
