using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Orders.Infrastructure.Auth;

public static class OAuthConfig
{
    public static IServiceCollection AddOAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication()
            .AddOpenIdConnect(options =>
            {
                options.Authority = configuration["OAuth:Authority"];
                options.ClientId = configuration["OAuth:ClientId"];
                options.ClientSecret = configuration["OAuth:ClientSecret"];
                options.ResponseType = "code";
                options.SaveTokens = true;
                options.GetClaimsFromUserInfoEndpoint = true;
            });

        services.AddAuthorization();
        return services;
    }
}
