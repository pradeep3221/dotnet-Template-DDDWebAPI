using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Host.Monolith.API.Startup.Swagger {
    public static class SwaggerConfig {
        public static void AddSwagger(IServiceCollection services) {
            services.AddSwaggerGen(c => {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Monolith API", Version = "v1" });
            });
        }
    }
}
