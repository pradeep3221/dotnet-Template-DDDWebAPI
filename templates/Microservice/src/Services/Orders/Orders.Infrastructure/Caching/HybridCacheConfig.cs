using Microsoft.Extensions.DependencyInjection;

namespace Orders.Infrastructure.Caching;

public static class HybridCacheConfig
{
    public static IServiceCollection AddHybridCache(this IServiceCollection services)
    {
        services.AddHybridCache(options =>
        {
            options.DefaultEntryOptions = new()
            {
                Expiration = TimeSpan.FromMinutes(5),
                LocalCacheExpiration = TimeSpan.FromMinutes(2)
            };
        });

        return services;
    }
}
