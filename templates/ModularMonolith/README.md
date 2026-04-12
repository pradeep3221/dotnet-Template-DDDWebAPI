# .NET DDD Modular Monolith Template

This template provides a production-grade .NET DDD modular monolith architecture, optimized for .NET 10, Clean Architecture, CQRS, Outbox, Domain Events, and strong module boundaries.

## Quick Start

```powershell
# Install template
cd templates/ModularMonolith
dotnet new install .

# Create new project
dotnet new ddd-modmonolith -n MyMonolithApp

# Create with specific options
dotnet new ddd-modmonolith -n MyMonolithApp \
  --DataAccess EFCore \
  --DatabaseProvider PostgreSQL \
  --Authentication JWT \
  --Messaging RabbitMQ

# Build & run
cd MyMonolithApp
dotnet build
dotnet run --project src/Host/Monolith.API
```

Swagger: `https://localhost:5001/swagger` | Health: `https://localhost:5001/health`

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

## 🛠️ How It Works

All production features are **automatically wired** in `Host/Monolith.API/Program.cs` via `dotnet new` template conditionals (`//#if`).
When you create a project with `--Authentication JWT --Caching Redis --Messaging RabbitMQ`, only the selected stacks are included in the generated code.

### What gets configured automatically:
- **MediatR + FluentValidation** pipeline (always included)
- **Database**: EF Core or Dapper with your chosen provider
- **Authentication**: JWT Bearer or OAuth2/OpenID Connect
- **Caching**: HybridCache, Redis, or InMemory
- **Messaging**: MassTransit with RabbitMQ, Kafka, or Azure Service Bus
- **Logging**: Serilog or built-in .NET logging
- **Swagger/OpenAPI** with JWT security definition
- **Health Checks** with conditional DB/Redis probes
- **API Versioning** (URL segment + header)
- **RFC 7807 ProblemDetails** exception middleware
- **Module Boundary Enforcement** via architecture tests
- **OpenTelemetry** tracing and metrics (optional)
- **Polly Resilience** retry/circuit breaker (optional)

### Key Files
| File | Purpose |
|------|--------|
| `Host/Monolith.API/Program.cs` | Full DI wiring with conditional `#if` directives |
| `Host/Monolith.API/Startup/ExceptionHandling/ExceptionMiddleware.cs` | RFC 7807 ProblemDetails error responses |
| `Modules/Orders/Orders.API/Controllers/OrdersController.cs` | REST-compliant controller with CRUD |
| `Modules/Orders/Orders.API/Endpoints/OrdersEndpoints.cs` | Minimal API alternative |
| `Modules/Orders/Orders.Domain/Aggregates/Order/Order.cs` | DDD aggregate with state machine |
| `Modules/Orders/Orders.Application/Commands/` | CQRS command handlers |
| `Modules/Orders/Orders.Infrastructure/Persistence/` | EF Core DbContext + configurations |
| `tests/ModuleBoundaryTests/` | Architecture tests enforcing layer dependencies |
