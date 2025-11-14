# .NET DDD Modular Monolith Template

This template provides a production-grade .NET DDD modular monolith architecture, optimized for .NET 9, Clean Architecture, CQRS, Outbox, Domain Events, and strong module boundaries.

## How to use
1. Copy the `ModularMonolith` folder to your project root.
2. Open the solution file and start development.

## Folder Structure
```
/src
 ├── BuildingBlocks
 │    ├── BuildingBlocks.Domain
 │    ├── BuildingBlocks.Application
 │    ├── BuildingBlocks.Infrastructure
 │    └── BuildingBlocks.Messaging
 │
 ├── Modules
 │    ├── Orders
 │    │    ├── Orders.API
 │    │    ├── Orders.Application
 │    │    ├── Orders.Domain
 │    │    └── Orders.Infrastructure
 │    │
 │    ├── Payments
 │    │    ├── Payments.API
 │    │    ├── Payments.Application
 │    │    ├── Payments.Domain
 │    │    └── Payments.Infrastructure
 │    │
 │    ├── Catalog
 │    │    ├── Catalog.API
 │    │    ├── Catalog.Application
 │    │    ├── Catalog.Domain
 │    │    └── Catalog.Infrastructure
 │    │
 │    └── Shared  (strictly limited)
 │
 └── Host
      ├── Monolith.API
      ├── Observability
      └── BackgroundJobs
/tests
 ├── UnitTests
 ├── IntegrationTests
 └── ModuleBoundaryTests
```

## Key Features
- DDD, CQRS, Outbox, Domain Events
- EF Core, Dapper, SQL Server, PostgreSQL, MySQL, SQLite, In-Memory
- AutoMapper, Mapster
- JWT Bearer, OAuth2/OpenID Connect
- Serilog, .NET logging
- HybridCache, Redis, In-Memory caching
- xUnit, NUnit
- Controllers, Minimal APIs
- MassTransit integration (RabbitMQ, Kafka)

## MassTransit Messaging Samples
- **RabbitMQ**: See `Orders.Infrastructure/Messaging/MassTransitRabbitMqConfig.cs`
- **Kafka**: See `Orders.Infrastructure/Messaging/MassTransitKafkaConfig.cs`
- **Consumer**: See `Orders.Infrastructure/Messaging/OrderCreatedConsumer.cs`
- **Producer**: See `Orders.Infrastructure/Messaging/OrderProducer.cs`
- **Endpoint**: See `Orders.API/Endpoints/OrderMessagingEndpoints.cs`
- **Saga**: See `Orders.Infrastructure/Messaging/OrderSaga.cs`
- **Request/Response**: See `Orders.Infrastructure/Messaging/OrderRequestConsumer.cs` and `Orders.API/Endpoints/OrderRequestEndpoints.cs`

## Customization
To use a specific stack, copy the relevant files and update DI registration in `Program.cs` and `DependencyInjection.cs` as needed.

For more details, see the sample files in each folder.

### 🎯 **Production-Ready Features**
- **CQRS Pattern** - MediatR with commands, queries, handlers
- **Validation** - FluentValidation with pipeline behaviors
- **API Versioning** - Built-in versioning support
- **Swagger/OpenAPI** - Interactive API documentation
- **Health Checks** - Comprehensive health monitoring
- **Global Exception Handling** - Centralized error middleware
- **Docker Support** - Dockerfile and docker-compose
- **CI/CD** - GitHub Actions workflow included
- **Best Practices** - SOLID principles, modern C# patterns

## 🛠️ Wiring Instructions for Production Features

To enable production-ready features in your Modular Monolith, follow these steps in `Host/Monolith.API/Program.cs`:

1. **Validation (FluentValidation)**
   - Register validators:
     ```csharp
     builder.Services.AddValidatorsFromAssembly(typeof(OrderValidator).Assembly);
     ```
   - Add pipeline behavior if using MediatR:
     ```csharp
     builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
     ```

2. **API Versioning**
   - Add versioning:
     ```csharp
     ApiVersioningConfig.AddApiVersioning(builder.Services);
     ```

3. **Swagger/OpenAPI**
   - Add Swagger:
     ```csharp
     SwaggerConfig.AddSwagger(builder.Services);
     ```
   - In `app.UseSwagger()` and `app.UseSwaggerUI()` in the middleware pipeline.

4. **Health Checks**
   - Register health checks:
     ```csharp
     HealthChecksConfig.AddHealthChecks(builder.Services);
     ```
   - Map endpoint:
     ```csharp
     app.MapHealthChecks("/health");
     ```

5. **Global Exception Handling**
   - Add middleware:
     ```csharp
     app.UseMiddleware<ExceptionMiddleware>();
     ```

6. **Docker Support**
   - Use the provided `Dockerfile` and `docker-compose.yml` to build and run containers.

7. **CI/CD**
   - The `.github/workflows/ci.yml` file provides a sample GitHub Actions workflow for build, test, and publish.

8. **Best Practices**
   - See `Startup/BestPractices/BestPractices.md` for guidelines.
