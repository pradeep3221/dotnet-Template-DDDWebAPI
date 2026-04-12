using Microsoft.AspNetCore.Builder;
using Serilog;

namespace Modules.Orders.Orders.Infrastructure.Logging;

public static class SerilogConfig
{
    public static WebApplicationBuilder AddSerilogLogging(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, loggerConfig) =>
            loggerConfig.ReadFrom.Configuration(context.Configuration)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day));
        return builder;
    }
}
