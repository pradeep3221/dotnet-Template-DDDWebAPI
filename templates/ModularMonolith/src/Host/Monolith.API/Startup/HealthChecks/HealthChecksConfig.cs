using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Monolith.API.Startup.HealthChecks;

public static class HealthChecksConfig
{
    public static IServiceCollection AddHealthChecksConfig(
        this IServiceCollection services, IConfiguration configuration)
    {
        var builder = services.AddHealthChecks();

        //#if (UseSqlServer)
        builder.AddSqlServer(
            configuration.GetConnectionString("DefaultConnection")!,
            name: "sqlserver");
        //#endif
        //#if (UseRedis)
        builder.AddRedis(
            configuration.GetConnectionString("Redis")!,
            name: "redis");
        //#endif

        builder.AddCheck("self",
            () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

        return services;
    }
}
