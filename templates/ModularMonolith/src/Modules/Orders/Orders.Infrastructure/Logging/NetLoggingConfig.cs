using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;

namespace Modules.Orders.Orders.Infrastructure.Logging;

public static class NetLoggingConfig
{
    public static WebApplicationBuilder AddNetLogging(this WebApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();
        builder.Logging.AddDebug();
        return builder;
    }
}
