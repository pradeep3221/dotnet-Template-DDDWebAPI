using Microsoft.Extensions.DependencyInjection;

namespace Orders.Infrastructure.Caching;

public static class InMemoryCacheConfig
{
    public static IServiceCollection AddInMemoryCache(this IServiceCollection services)
    {
        services.AddMemoryCache();
        return services;
    }
}
