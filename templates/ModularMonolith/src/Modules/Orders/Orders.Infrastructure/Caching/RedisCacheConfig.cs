using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Modules.Orders.Orders.Infrastructure.Caching;

public static class RedisCacheConfig
{
    public static IServiceCollection AddRedisCache(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis");
            options.InstanceName = "ModularMonolith_";
        });
        return services;
    }
}
