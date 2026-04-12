using Microsoft.Extensions.DependencyInjection;

namespace Modules.Orders.Orders.Infrastructure.Caching;

public static class HybridCacheConfig
{
    public static IServiceCollection AddHybridCache(this IServiceCollection services)
    {
        services.AddHybridCache(options =>
        {
            options.DefaultEntryOptions = new()
            {
                Expiration = TimeSpan.FromMinutes(5),
                LocalCacheExpiration = TimeSpan.FromMinutes(1)
            };
        });
        return services;
    }
}
