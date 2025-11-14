using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Orders.API.Startup.Swagger {
    public static class SwaggerConfig {
        public static void AddSwagger(IServiceCollection services) {
            services.AddSwaggerGen(c => {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Orders API", Version = "v1" });
            });
        }
    }
}
