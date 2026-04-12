using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Modules.Orders.Orders.Infrastructure.Auth;

public static class OAuthConfig
{
    public static IServiceCollection AddOAuth(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = "Cookies";
            options.DefaultChallengeScheme = "OpenIdConnect";
        })
        .AddCookie("Cookies")
        .AddOpenIdConnect("OpenIdConnect", options =>
        {
            options.Authority = configuration["OAuth:Authority"];
            options.ClientId = configuration["OAuth:ClientId"];
            options.ClientSecret = configuration["OAuth:ClientSecret"];
            options.ResponseType = "code";
            options.SaveTokens = true;
        });

        return services;
    }
}
