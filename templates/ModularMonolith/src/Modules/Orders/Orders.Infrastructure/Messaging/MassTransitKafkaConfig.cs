using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Modules.Orders.Orders.Infrastructure.Messaging;

public static class MassTransitKafkaConfig
{
    public static IServiceCollection AddKafka(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMassTransit(x =>
        {
            x.UsingInMemory((context, cfg) => cfg.ConfigureEndpoints(context));
            x.AddRider(rider =>
            {
                rider.AddProducer<OrderCreatedIntegrationEvent>("order-created");
                rider.AddConsumer<OrderCreatedConsumer>();
                rider.UsingKafka((context, k) =>
                {
                    k.Host(configuration.GetConnectionString("Kafka") ?? "localhost:9092");
                    k.TopicEndpoint<OrderCreatedIntegrationEvent>("order-created", "monolith-group", e =>
                    {
                        e.ConfigureConsumer<OrderCreatedConsumer>(context);
                    });
                });
            });
        });
        return services;
    }
}

public record OrderCreatedIntegrationEvent(Guid OrderId, DateTime OccurredOn);
