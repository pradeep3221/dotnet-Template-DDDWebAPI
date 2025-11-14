using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace Modules.Orders.Orders.Infrastructure.Messaging {
    public static class MassTransitRabbitMqConfig {
        public static void AddRabbitMq(IServiceCollection services) {
            services.AddMassTransit(x => {
                x.UsingRabbitMq((context, cfg) => {
                    cfg.Host("rabbitmq://localhost");
                    // Configure endpoints, consumers, etc.
                });
            });
        }
    }
}
