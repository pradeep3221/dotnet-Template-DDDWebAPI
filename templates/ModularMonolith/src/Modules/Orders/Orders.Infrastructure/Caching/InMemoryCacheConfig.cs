using Microsoft.Extensions.DependencyInjection;

namespace Modules.Orders.Orders.Infrastructure.Caching;

public static class InMemoryCacheConfig
{
    public static IServiceCollection AddInMemoryCache(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddDistributedMemoryCache();
        return services;
    }
}
