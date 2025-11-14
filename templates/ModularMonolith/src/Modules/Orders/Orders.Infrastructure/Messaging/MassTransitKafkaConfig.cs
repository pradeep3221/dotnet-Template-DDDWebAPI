using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace Modules.Orders.Orders.Infrastructure.Messaging {
    public static class MassTransitKafkaConfig {
        public static void AddKafka(IServiceCollection services) {
            services.AddMassTransit(x => {
                x.UsingKafka((context, cfg) => {
                    cfg.Host("localhost:9092");
                    // Configure topics, consumers, etc.
                });
            });
        }
    }
}
