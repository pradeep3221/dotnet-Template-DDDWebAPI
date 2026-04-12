using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Orders.API.Startup.HealthChecks;

public static class HealthChecksConfig
{
    public static IServiceCollection AddHealthChecksConfig(
        this IServiceCollection services, IConfiguration configuration)
    {
        var builder = services.AddHealthChecks();

        var sqlConn = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrEmpty(sqlConn))
            builder.AddSqlServer(sqlConn, name: "sqlserver");

        var redisConn = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrEmpty(redisConn))
            builder.AddRedis(redisConn, name: "redis");

        builder.AddCheck("self", () =>
            Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

        return services;
    }
}
