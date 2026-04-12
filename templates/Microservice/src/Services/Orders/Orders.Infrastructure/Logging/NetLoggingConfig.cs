using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;

namespace Orders.Infrastructure.Logging;

public static class NetLoggingConfig
{
    public static WebApplicationBuilder AddDefaultLogging(this WebApplicationBuilder builder)
    {
        builder.Logging
            .ClearProviders()
            .AddConsole()
            .AddDebug()
            .SetMinimumLevel(LogLevel.Information);

        return builder;
    }
}
