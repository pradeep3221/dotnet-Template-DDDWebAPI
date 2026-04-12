# .NET DDD Project Templates 2026

This repository provides two production-grade .NET 10 DDD architectures:
Ready-to-use Microservice or Modular Monolith Starter Template
- **Microservice** (`templates/Microservice`)
- **Modular Monolith** (`templates/ModularMonolith`)

## Quick Start

### Installation
```powershell
# Install Microservice template
cd templates/Microservice
dotnet new install .

# Install Modular Monolith template
cd templates/ModularMonolith
dotnet new install .

# Verify installation
dotnet new list ddd
```

### Create New Project
```powershell
# Microservice (interactive - prompts for each option)
dotnet new ddd-microservice -n MyOrderService

# Microservice with specific options
dotnet new ddd-microservice -n MyOrderService \
  --DataAccess EFCore \
  --DatabaseProvider SqlServer \
  --Mapper AutoMapper \
  --Authentication JWT \
  --Caching HybridCache \
  --TestingFramework xUnit \
  --Messaging RabbitMQ \
  --Observability OpenTelemetry \
  --IncludeDocker true \
  --IncludeGitHubActions true

# Modular Monolith
dotnet new ddd-modmonolith -n MyMonolithApp

# Modular Monolith with specific options
dotnet new ddd-modmonolith -n MyMonolithApp \
  --DataAccess EFCore \
  --DatabaseProvider PostgreSQL \
  --Authentication JWT \
  --Caching Redis \
  --Messaging AzureServiceBus
```

### Template Parameters
| Parameter | Options | Default |
|-----------|---------|---------|
| `--DatabaseProvider` | SqlServer, PostgreSQL, MySQL, SQLite, InMemory | SqlServer |
| `--DataAccess` | EFCore, Dapper | EFCore |
| `--Mapper` | AutoMapper, Mapster | AutoMapper |
| `--Authentication` | JWT, OAuth2 | JWT |
| `--Logging` | Serilog, Default | Serilog |
| `--Caching` | HybridCache, Redis, InMemory, None | InMemory |
| `--TestingFramework` | xUnit, NUnit | xUnit |
| `--ApiStyle` | Controllers, MinimalApis | Controllers |
| `--Messaging` | RabbitMQ, AzureServiceBus, Kafka, None | None |
| `--Observability` | OpenTelemetry, None | None |
| `--Resilience` | true/false | false |
| `--UseSwagger` | true/false | true |
| `--UseHealthChecks` | true/false | true |
| `--IncludeDocker` | true/false | true |
| `--IncludeGitHubActions` | true/false | true |

## Scaffold Document

- [ScaffoldDotNetDDDTemplate.md](ScaffoldDotNetDDDTemplate.md)

## How to use (Manual)

1. Choose your preferred architecture:
   - `templates/Microservice` for microservice-based solution
   - `templates/ModularMonolith` for modular monolith solution
2. Copy the desired folder to your project root.
3. Open the solution file and start development.

Each template includes recommended folder structure, sample .csproj files, and boilerplate code for DDD, CQRS, Outbox, and Clean Architecture.


---

Below is a **clean, practical, modern .NET DDD project structure** you can directly use for microservices or modular monoliths.
Optimized for **.NET 10**, **Clean Architecture + DDD + CQRS**, with Outbox, Domain Events, DI boundaries, and Testing.

---

# ✅ **Recommended .NET DDD Project Structure**

```
src/
 ├── BuildingBlocks/
 │    ├── BuildingBlocks.Domain/
 │    ├── BuildingBlocks.Application/
 │    ├── BuildingBlocks.Infrastructure/
 │    └── BuildingBlocks.Web/
 │
 ├── Services/
 │    └── Orders/
 │         ├── Orders.API/
 │         ├── Orders.Application/
 │         ├── Orders.Domain/
 │         └── Orders.Infrastructure/
 │
 └── Web/
      └── ApiGateway/  (optional)
tests/
 ├── UnitTests/
 ├── IntegrationTests/
 └── AcceptanceTests/
```

---

# 🔥 **Detailed Description (Per Layer)**

Use this as your checklist when setting up a real project.

---

## **1. Orders.Domain (Pure DDD Domain Layer)**

**Contains:**

* `Aggregates`

  * Aggregate Roots
  * Entities
  * Value Objects
* `Domain Events`
* `Domain Exceptions`
* `Repositories (Interfaces only)`
* `Specifications`
* `Services` (Domain Services, pure logic)

**Example structure:**

```
Orders.Domain/
 ├── Aggregates/
 │     └── Order/
 │          ├── Order.cs
 │          ├── OrderItem.cs
 │          ├── OrderId.cs (Value Object)
 │          ├── Events/
 │          │     └── OrderCreatedEvent.cs
 │          └── Specifications/
 │                └── OrderByStatusSpec.cs
 ├── Exceptions/
 │     └── OrderNotFoundException.cs
 ├── Services/
 │     └── PricingService.cs
 └── Repositories/
       └── IOrderRepository.cs
```

### ⭐ Key Rules

* **No EF Core**
* **No external packages**
* **Pure business logic**
* **No references to other layers**

---

## **2. Orders.Application (Use Cases / CQRS Layer)**

**Contains:**

* Commands + CommandHandlers
* Queries + QueryHandlers
* DTOs / ViewModels
* Application Events
* Mediator (MediatR or built-in request pipelines)
* Interfaces for infrastructure (e.g., `IEmailService`)

```
Orders.Application/
 ├── Commands/
 │     ├── CreateOrder/
 │     │     ├── CreateOrderCommand.cs
 │     │     ├── CreateOrderHandler.cs
 │     │     └── CreateOrderValidator.cs
 │     ├── CancelOrder/
 │     └── ...
 ├── Queries/
 │     └── GetOrderById/
 │           ├── GetOrderByIdQuery.cs
 │           └── GetOrderByIdHandler.cs
 ├── Common/
 │     ├── Behaviors/
 │     ├── Exceptions/
 │     └── Mapping/
 ├── DTOs/
 │     └── OrderDto.cs
 └── Abstractions/
       └── IOrderRepository.cs
```

### ⭐ Key Rules

* **Orchestrates domain**
* **Uses domain model**
* **Does not know EF**
* **Thin validation + mapping**

---

## **3. Orders.Infrastructure (Technical Layer)**

**Contains:**

* EF Core DbContext
* Migrations
* Repositories (EF implementation)
* Outbox
* Background processors
* Integrations (Email, Kafka, KurrentDB, etc.)
* Configurations

```
Orders.Infrastructure/
 ├── Persistence/
 │     ├── OrdersDbContext.cs
 │     ├── Configurations/
 │     │     └── OrderConfiguration.cs
 │     ├── Migrations/
 │     │     └── *.cs
 │     └── Repositories/
 │           └── OrderRepository.cs
 ├── Outbox/
 │     ├── OutboxMessage.cs
 │     ├── OutboxProcessor.cs
 │     └── OutboxPublisher.cs
 ├── Integrations/
 │     └── EmailService.cs
 └── DependencyInjection.cs
```

### ⭐ Key Rules

* Implements application abstractions
* Contains database technology (EF)
* Converts domain → persistence models if needed

---

## **4. Orders.API (Presentation Layer)**

**Contains:**

* Controllers / Minimal APIs
* Request/Response models
* API filters / middleware
* DI setup
* Health checks
* Swagger

```
Orders.API/
 ├── Controllers/
 │     └── OrdersController.cs
 ├── Endpoints/
 ├── Filters/
 ├── Middleware/
 ├── Models/
 │     └── CreateOrderRequest.cs
 └── Program.cs
```

### ⭐ Key Rules

* Should not contain business logic
* Maps incoming requests → commands
* Sends commands to application layer

---

# 🧱 Building Blocks (Reusable primitives)

Example contents:

### **BuildingBlocks.Domain**

* Base Entity
* AggregateRoot
* ValueObject
* DomainEvent
* IDomainEventDispatcher

### **BuildingBlocks.Application**

* Result<T>
* Failure<T>
* Error types
* Logging behavior
* Validation behavior
* Transaction behavior
* Mediator helpers

### **BuildingBlocks.Infrastructure**

* EF Core base context
* Outbox base
* IntegrationEvent base / event bus

### **BuildingBlocks.Web**

* Base controller
* ProblemDetails extensions

---

# 📦 Test Project Structure

```
tests/
 ├── Orders.UnitTests/
 │     └── Domain/
 │     └── Application/
 ├── Orders.IntegrationTests/
 │     └── API/
 └── Orders.EndToEndTests/
```

---

# ⚡ Optional: Additional Folders for Enterprise-Level DDD

```
src/
 ├── Modules/   (for modular monolith)
 ├── Sagas/     (state machines)
 ├── BFF/       (backend for frontend)
 ├── ApiGateway/
 └── Observability/
```

---

Perfect — below are **two complete, production-grade .NET DDD project structures**:
1️⃣ **Microservice Architecture (each service isolated)**
2️⃣ **Modular Monolith Architecture (one codebase, feature-isolated modules)**

Both follow **DDD + Clean Architecture + CQRS + Outbox Pattern + Domain Events**.

---

# ✅ **1. MICROservice DDD Architecture (per service)**

Use this when each domain/service is a separate deployable unit (Orders, Payments, Catalog, etc.).

```
src/
 ├── BuildingBlocks/
 │    ├── BuildingBlocks.Domain/
 │    ├── BuildingBlocks.Application/
 │    ├── BuildingBlocks.Infrastructure/
 │    └── BuildingBlocks.Messaging/
 │
 ├── Services/
 │    ├── Orders/
 │    │    ├── Orders.API/
 │    │    ├── Orders.Application/
 │    │    ├── Orders.Domain/
 │    │    └── Orders.Infrastructure/
 │    │
 │    ├── Payments/
 │    │    ├── Payments.API/
 │    │    ├── Payments.Application/
 │    │    ├── Payments.Domain/
 │    │    └── Payments.Infrastructure/
 │    │
 │    ├── Catalog/
 │    │    ├── Catalog.API/
 │    │    ├── Catalog.Application/
 │    │    ├── Catalog.Domain/
 │    │    └── Catalog.Infrastructure/
 │    │
 │    └── ... (any other service)
 │
 └── Web/
      └── ApiGateway (YARP or Ocelot)
tests/
 ├── UnitTests/
 ├── IntegrationTests/
 └── EndToEndTests/
```

---

## 🔍 Breakdown (Microservice)

### 🟦 **Domain**

Pure DDD — aggregates, value objects.

```
Orders.Domain/
 ├── Aggregates/
 ├── ValueObjects/
 ├── DomainEvents/
 ├── Exceptions/
 └── Repositories/
```

### 🟩 **Application**

CQRS, Use Cases, Validators, DTOs.

```
Orders.Application/
 ├── Commands/
 ├── Queries/
 ├── Handlers/
 ├── DTOs/
 └── Abstractions/
```

### 🟪 **Infrastructure**

Database, Repositories, Messaging, Outbox.

```
Orders.Infrastructure/
 ├── Persistence/
 ├── Configurations/
 ├── Repositories/
 ├── Outbox/
 ├── Integrations/
 └── Messaging/
```

### 🟥 **API**

Endpoints, DI, Serialization, Filters.

```
Orders.API/
 ├── Endpoints/
 ├── Controllers/
 ├── Models/
 ├── Filters/
 └── Program.cs
```

---

# 🧱 Shared BuildingBlocks (Microservice)

```
BuildingBlocks/
 ├── Domain/         (Entity, ValueObject, DomainEvent)
 ├── Application/    (Result<T>, Mediator Behaviors)
 ├── Infrastructure/ (BaseDbContext, Outbox base)
 └── Messaging/      (EventBus abstraction, Kafka/RabbitMQ/ServiceBus impl)
```

---

# 🎯 When to use Microservices?

* When each business domain must scale independently
* When teams own separate services
* When resilience and isolated deployments matter
* When cross-service communication uses events (Kafka, RabbitMQ, etc.)

---

# ✅ **2. MODULAR MONOLITH DDD ARCHITECTURE (recommended for large apps)**

All modules inside **one solution**, but isolated like microservices.

```
src/
 ├── BuildingBlocks/
 │    ├── Domain/
 │    ├── Application/
 │    ├── Infrastructure/
 │    └── Messaging/
 │
 ├── Modules/
 │    ├── Orders/
 │    │    ├── Orders.API/
 │    │    ├── Orders.Application/
 │    │    ├── Orders.Domain/
 │    │    └── Orders.Infrastructure/
 │    │
 │    ├── Payments/
 │    │    ├── Payments.API/
 │    │    ├── Payments.Application/
 │    │    ├── Payments.Domain/
 │    │    └── Payments.Infrastructure/
 │    │
 │    ├── Catalog/
 │    │    ├── Catalog.API/
 │    │    ├── Catalog.Application/
 │    │    ├── Catalog.Domain/
 │    │    └── Catalog.Infrastructure/
 │    │
 │    └── Shared/ (module-to-module VO/Events ONLY if needed)
 │
 ├── Host/
 │    ├── Monolith.API/
 │    ├── Observability/
 │    └── BackgroundJobs/
 │
 └── Web/
      └── AdminUI/ (optional)
tests/
```

---

## 🔍 Breakdown (Modular Monolith)

### 🟦 **Modules/{ModuleName}.Domain**

Same as Microservices but internal to monolith.

### 🟩 **Modules/{ModuleName}.Application**

CQRS + Behaviors.

### 🟪 **Modules/{ModuleName}.Infrastructure**

EF Mappings stored **per module**, not global.

### 🟥 **Modules/{ModuleName}.API**

Each module defines endpoints separately.

### 🟨 **Host/Monolith.API**

Combines all module endpoints:

* global DI root
* authentication, authz
* transaction boundary
* DB context per module or shared

---

# 🧱 Shared Building Blocks (Modular Monolith)

Same as microservices, but internal:

```
BuildingBlocks/
 ├── Domain/
 ├── Application/
 ├── Infrastructure/
 ├── Messaging/
 └── Web/
```

---

# 🔥 Microservices vs Modular Monolith — Quick Comparison

| Feature       | Microservices               | Modular Monolith             |
| ------------- | --------------------------- | ---------------------------- |
| Deployment    | Independent                 | Single                       |
| DB            | Per service                 | Shared or per module         |
| Communication | Events / HTTP               | In-process calls             |
| Latency       | network                     | in-memory                    |
| Complexity    | High                        | Medium                       |
| Best for      | Many teams, scaling domains | Single team, evolving system |

---

Below is a **complete, production-ready .NET DDD Microservice template** you can directly copy into your repo.
It includes **folders + sample files + recommended patterns** for:

✔ DDD
✔ Clean Architecture
✔ CQRS
✔ Domain Events
✔ Outbox Pattern
✔ EF Core
✔ Modular BuildingBlocks
✔ Kafka/RabbitMQ integration optional

---

# ✅ **.NET DDD Microservice Template (Full Folder Structure)**

```
/src
 ├── BuildingBlocks
 │    ├── BuildingBlocks.Domain
 │    ├── BuildingBlocks.Application
 │    ├── BuildingBlocks.Infrastructure
 │    └── BuildingBlocks.Messaging
 │
 ├── Services
 │    └── Orders
 │         ├── Orders.API
 │         ├── Orders.Application
 │         ├── Orders.Domain
 │         └── Orders.Infrastructure
 │
 └── Web
      └── ApiGateway  (optional)

 /tests
   ├── Orders.UnitTests
   ├── Orders.IntegrationTests
   └── Orders.FunctionalTests
```

---

# 🟦 **1. BuildingBlocks (Shared Library for All Microservices)**

## 📁 `BuildingBlocks.Domain`

```
BuildingBlocks.Domain/
 ├── Abstractions/
 │     ├── IDomainEvent.cs
 │     ├── IAggregateRoot.cs
 │     └── IHasDomainEvents.cs
 ├── Entity.cs
 ├── AggregateRoot.cs
 ├── ValueObject.cs
 ├── DomainEventBase.cs
 └── Result/
       ├── Result.cs
       └── Error.cs
```

### ✔ Purpose

* Shared DDD primitives
* Domain events base
* Result<> pattern
* No external library dependencies

---

## 📁 `BuildingBlocks.Application`

```
BuildingBlocks.Application/
 ├── Behaviors/
 │     ├── ValidationBehavior.cs
 │     ├── LoggingBehavior.cs
 │     └── TransactionBehavior.cs
 ├── Abstractions/
 │     ├── ICommand.cs
 │     ├── IQuery.cs
 │     └── IUnitOfWork.cs
 ├── ExceptionHandling/
 └── Mediator/ (if using MediatR or custom mediator)
```

### ✔ Purpose

* CQRS abstractions
* Pipeline behaviors for MediatR
* Application-wide exceptions

---

## 📁 `BuildingBlocks.Infrastructure`

```
BuildingBlocks.Infrastructure/
 ├── Persistence/
 │     ├── EfRepository.cs
 │     ├── UnitOfWork.cs
 │     └── BaseDbContext.cs
 ├── Outbox/
 │     ├── OutboxMessage.cs
 │     ├── OutboxPublisher.cs
 │     └── OutboxBackgroundService.cs
 ├── Configuration/
 └── DependencyInjection.cs
```

### ✔ Purpose

* EF Base Context
* Outbox publisher base
* Background worker base

---

## 📁 `BuildingBlocks.Messaging`

```
BuildingBlocks.Messaging/
 ├── IntegrationEvents/
 ├── IEventBus.cs
 ├── IKafkaProducer.cs
 ├── IRabbitMqProducer.cs
 └── MessagingOptions.cs
```

### ✔ Purpose

* Abstraction for event publishing
* Kafka / RabbitMQ adapters

---

# 🟧 **2. Microservice: Orders Service**

```
Orders/
 ├── Orders.Domain
 ├── Orders.Application
 ├── Orders.Infrastructure
 └── Orders.API
```

---

# 🟦 **Orders.Domain (Pure DDD)**

```
Orders.Domain/
 ├── Aggregates/
 │     └── Order/
 │          ├── Order.cs
 │          ├── OrderItem.cs
 │          ├── OrderId.cs (ValueObject)
 │          ├── Events/
 │          │     └── OrderCreatedEvent.cs
 │          └── Rules/
 ├── Exceptions/
 └── Repositories/
       └── IOrderRepository.cs
```

### 📌 Example: `Order.cs`

```csharp
public class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderItem> _items = new();

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public static Order Create(OrderId id, List<OrderItem> items)
    {
        var order = new Order(id);
        order._items.AddRange(items);

        order.RaiseDomainEvent(new OrderCreatedEvent(order.Id));

        return order;
    }
}
```

---

# 🟩 **Orders.Application (Use Cases / CQRS)**

```
Orders.Application/
 ├── Commands/
 │     ├── CreateOrder/
 │     │     ├── CreateOrderCommand.cs
 │     │     ├── CreateOrderCommandHandler.cs
 │     │     └── CreateOrderValidator.cs
 ├── Queries/
 │     └── GetOrderById/
 │           ├── GetOrderByIdQuery.cs
 │           └── GetOrderByIdHandler.cs
 ├── DTOs/
 │     └── OrderDto.cs
 ├── Mappings/
 └── DependencyInjection.cs
```

### 📌 Example Command

```csharp
public sealed record CreateOrderCommand(List<OrderItemDto> Items) : ICommand<Guid>;
```

### 📌 Example Handler

```csharp
public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _repository;
    private readonly IUnitOfWork _uow;

    public async Task<Guid> Handle(CreateOrderCommand command, CancellationToken ct)
    {
        var order = Order.Create(OrderId.New(), command.Items.ToDomain());

        _repository.Add(order);
        await _uow.SaveChangesAsync(ct);

        return order.Id.Value;
    }
}
```

---

# 🟪 **Orders.Infrastructure (EF + Outbox)**

```
Orders.Infrastructure/
 ├── Persistence/
 │     ├── OrdersDbContext.cs
 │     ├── Configurations/
 │     │     └── OrderConfiguration.cs
 │     ├── Migrations/
 │     └── Repositories/
 │           └── OrderRepository.cs
 ├── Outbox/
 │     ├── OrderOutboxMessageFactory.cs
 ├── Messaging/
 │     └── KafkaOrderProducer.cs
 ├── Integration/
 │     └── PaymentServiceClient.cs
 └── DependencyInjection.cs
```

### 📌 Example Repository

```csharp
public class OrderRepository : IOrderRepository
{
    private readonly OrdersDbContext _db;

    public Task<Order?> GetByIdAsync(OrderId id)
        => _db.Orders.Include(x => x.Items).FirstOrDefaultAsync(o => o.Id == id);
}
```

---

# 🟥 **Orders.API (Endpoints)**

```
Orders.API/
 ├── Endpoints/
 │     └── OrdersEndpoints.cs
 ├── Models/
 │     └── CreateOrderRequest.cs
 ├── Filters/
 ├── Middleware/
 ├── Program.cs
 └── appsettings.json
```

### 📌 Minimal API Example

```csharp
app.MapPost("/orders", async (CreateOrderRequest req, ISender mediator) =>
{
    var cmd = new CreateOrderCommand(req.Items);
    var result = await mediator.Send(cmd);
    return Results.Created($"/orders/{result}", result);
});
```

---

# 🔥 **3. ApiGateway (Optional)**

```
Web/ApiGateway/
 ├── yarp.json
 ├── Program.cs
 └── appsettings.json
```

---

# 🧪 **4. Test Projects**

```
/tests
 ├── Orders.UnitTests
 ├── Orders.IntegrationTests
 └── Orders.FunctionalTests
```

---
generate:

* Folder structure
* Empty class files
* Pre-filled code for
  ✔ Domain
  ✔ Application
  ✔ Infrastructure
  ✔ API
  ✔ Outbox
  ✔ Event Bus
  ✔ DB context with Configurations
  ✔ DI bootstrap
  
---

  Below is a **complete, production-grade .NET DDD Modular Monolith Template** — ready to copy into your repository.
Designed for **large-scale enterprise systems** with strong boundaries, CQRS, DDD, Outbox, module isolation, and clean layering.

This is the **same architecture real companies use** before (or instead of) going to microservices.

---

# ✅ **.NET DDD Modular Monolith Template**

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

---

# 🧱 **1. BuildingBlocks (shared foundation)**

These libraries contain **cross-cutting primitives** that *every* module can consume.

---

## 📁 BuildingBlocks.Domain

```
BuildingBlocks.Domain/
 ├── Base/
 │     ├── Entity.cs
 │     ├── AggregateRoot.cs
 │     ├── ValueObject.cs
 │     └── DomainEvent.cs
 ├── Interfaces/
 │     └── IDomainEvent.cs
 └── Results/
       ├── Result.cs
       ├── Error.cs
       └── DomainException.cs
```

**Used for:**

* DDD base types
* Base domain events
* Result/Error pattern

---

## 📁 BuildingBlocks.Application

```
BuildingBlocks.Application/
 ├── Abstractions/
 │     ├── ICommand.cs
 │     ├── IQuery.cs
 │     ├── IUnitOfWork.cs
 │     └── IModuleRequest.cs   (internal mediator routing)
 ├── Behaviors/
 │     ├── ValidationBehavior.cs
 │     ├── LoggingBehavior.cs
 │     └── TransactionBehavior.cs
 ├── Mediator/
 │     ├── IModuleMediator.cs
 │     └── ModuleMediator.cs
 └── Exceptions/
```

**Used for:**

* CQRS
* Global pipeline behaviors
* Cross-module request routing (via ModuleMediator)

---

## 📁 BuildingBlocks.Infrastructure

```
BuildingBlocks.Infrastructure/
 ├── Persistence/
 │     ├── MonolithDbContext.cs    (shared context OR per-module db)
 │     └── EfRepository.cs
 ├── Outbox/
 │     ├── OutboxMessage.cs
 │     ├── OutboxProcessor.cs
 │     └── DomainEventDispatcher.cs
 ├── Config/
 └── DependencyInjection.cs
```

**Used for:**

* Base EF implementation
* Outbox pattern
* Domain event dispatching

---

## 📁 BuildingBlocks.Messaging

```
BuildingBlocks.Messaging/
 ├── IntegrationEvents/
 ├── IIntegrationEventBus.cs
 ├── IKafkaProducer.cs
 ├── IRabbitMqProducer.cs
 └── MessagingOptions.cs
```

**Used for:**

* In-monolith pub/sub
* Future-proofing for extracting modules to microservices

---

# 🧩 **2. MODULES (DDD Bounded Contexts)**

Each module contains **DDD Layers** inside it:

✔ Domain
✔ Application
✔ Infrastructure
✔ API

Modules cannot reference each other **directly**.

Communication happens through:

* Module events
* `IModuleMediator`
* Integration-style events

---

# 🟦 **Example Module: Orders**

```
Modules/Orders
 ├── Orders.Domain
 ├── Orders.Application
 ├── Orders.Infrastructure
 └── Orders.API
```

---

# 🔵 **Orders.Domain (Pure DDD)**

```
Orders.Domain/
 ├── Aggregates/
 │     └── Order/
 │          ├── Order.cs
 │          ├── OrderItem.cs
 │          ├── OrderId.cs  (Value Object)
 │          ├── Events/
 │          │     └── OrderCreatedEvent.cs
 │          └── Rules/
 ├── ValueObjects/
 ├── Exceptions/
 └── Repositories/
       └── IOrderRepository.cs
```

### Sample Aggregate

```csharp
public class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderItem> _items = new();

    public static Order Create(OrderId id, List<OrderItem> items)
    {
        var order = new Order(id);
        order._items.AddRange(items);
        order.AddDomainEvent(new OrderCreatedEvent(order.Id));
        return order;
    }
}
```

---

# 🟩 **Orders.Application (CQRS UseCases)**

```
Orders.Application/
 ├── Commands/
 │     ├── CreateOrder/
 │     │     ├── CreateOrderCommand.cs
 │     │     ├── Handler.cs
 │     │     └── Validator.cs
 ├── Queries/
 │     └── GetOrderById/
 │           ├── Query.cs
 │           └── Handler.cs
 ├── DTOs/
 │     └── OrderDto.cs
 ├── Mapping/
 └── DependencyInjection.cs
```

### Sample Command

```csharp
public sealed record CreateOrderCommand(List<OrderItemDto> Items) : ICommand<Guid>;
```

---

# 🟪 **Orders.Infrastructure (Persistence)**

```
Orders.Infrastructure/
 ├── Persistence/
 │     ├── OrdersDbContext.cs   (if module has own DB)
 │     ├── Configurations/
 │     │     └── OrderConfiguration.cs
 │     ├── Repositories/
 │     │     └── OrderRepository.cs
 │     └── Migrations/
 ├── Outbox/
 │     ├── OrderOutboxMessageFactory.cs
 └── DependencyInjection.cs
```

> Modular monolith allows:
>
> * single shared DB
> * OR each module has its **separate schema**

---

# 🟥 **Orders.API (Module Endpoints)**

```
Orders.API/
 ├── Endpoints/
 │     └── OrdersEndpoints.cs
 ├── Models/
 │     └── CreateOrderRequest.cs
 ├── Filters/
 ├── Middleware/
 ├── Module.cs             <-- registers module
 └── DependencyInjection.cs
```

### Minimal API endpoint example

```csharp
app.MapPost("/orders", async (CreateOrderRequest req, IModuleMediator mediator) =>
{
    var cmd = new CreateOrderCommand(req.Items);
    var id = await mediator.Send(cmd);
    return Results.Created($"/orders/{id}", id);
});
```

---

# 🧭 **3. Host Project (Monolith Entrypoint)**

```
Host/Monolith.API/
 ├── Modules/
 │     ├── ModuleRegistration.cs
 ├── Middleware/
 ├── Observability/
 ├── Program.cs
 └── appsettings.json
```

### Responsibilities

* Load all modules dynamically
* Configure DI per module
* Configure EF (shared or per module)
* Seal module boundaries
* Centralized logging, auth, rate limits

---

# 🔒 **4. Module Boundary Enforcement**

Boundary tests are important for modular monoliths.

```
tests/ModuleBoundaryTests/
 ├── OrdersBoundaryTests.cs
 └── PaymentsBoundaryTests.cs
```

### Example Rule

* Application should not reference Infrastructure
* Domain must not reference Application
* Modules must not reference each other directly

---

# 🔥 BONUS — Cross-Module Communication

## **1. Module Mediator (in-memory request routing)**

Used like microservice internal API calls.

```csharp
await mediator.Send(new GetCustomerQuery(customerId)); 
```

## **2. Domain Events (intra-module)**

Only within module.

## **3. Module Events (inter-module)**

Placed under:

```
Modules/Shared/Events/
```

---

# ⚙️ Fully Configurable Stack Options

This template includes samples for all major architectural choices. You can select and customize any option for your project:

## Database Architecture
- **Shared DbContext**: See `Infrastructure/Persistence/SharedDbContext.cs`
- **Per-Module DbContext**: See `Infrastructure/Persistence/OrdersDbContext.cs`, `Modules/{Module}/Infrastructure/Persistence/{Module}DbContext.cs`

## Data Access
- **Entity Framework Core**: See `Infrastructure/DataAccess/EfOrderRepository.cs`
- **Dapper**: See `Infrastructure/DataAccess/DapperOrderRepository.cs`

## Databases
- **SQL Server, PostgreSQL, MySQL, SQLite, In-Memory**: Sample connection strings in `appsettings.json`, DI setup in `Infrastructure/DependencyInjection.cs`

## Object Mapping
- **AutoMapper**: See `Infrastructure/Mapping/AutoMapperProfile.cs`
- **Mapster**: See `Infrastructure/Mapping/MapsterConfig.cs`

## Authentication
- **JWT Bearer**: See `Infrastructure/Auth/JwtAuthConfig.cs`
- **OAuth2/OpenID Connect**: See `Infrastructure/Auth/OAuthConfig.cs`

## Logging
- **Serilog**: See `Infrastructure/Logging/SerilogConfig.cs`
- **.NET built-in logging**: See `Infrastructure/Logging/NetLoggingConfig.cs`

## Caching
- **HybridCache**: See `Infrastructure/Caching/HybridCacheConfig.cs`
- **Redis**: See `Infrastructure/Caching/RedisCacheConfig.cs`
- **In-Memory**: See `Infrastructure/Caching/InMemoryCacheConfig.cs`
- **None**: Remove caching DI registration

## Testing
- **xUnit**: See `tests/UnitTests/Orders/OrderTests.cs`
- **NUnit**: See `tests/UnitTests/Orders/OrderTestsNUnit.cs`

## API Style
- **Controllers**: See `API/Controllers/OrdersController.cs`
- **Minimal APIs**: See `API/Endpoints/OrdersEndpoints.cs`

## Massaging with masstransit
- **RabbitMQ**: See `Infrastructure/Messaging/MassTransitRabbitMqConfig.cs` for sample MassTransit + RabbitMQ integration.
- **Kafka**: See `Infrastructure/Messaging/MassTransitKafkaConfig.cs` for sample MassTransit + Kafka integration.
- **Consumer Example**: See `Infrastructure/Messaging/OrderCreatedConsumer.cs` for a sample event consumer.
- **Producer Example**: See `Infrastructure/Messaging/OrderProducer.cs` for a sample event producer.
- **Endpoint Example**: See `API/Endpoints/OrderMessagingEndpoints.cs` for publishing events via API.
- **Saga Example**: See `Infrastructure/Messaging/OrderSaga.cs` for a sample saga orchestration.
- **Request/Response Example**: See `Infrastructure/Messaging/OrderRequestConsumer.cs` and `API/Endpoints/OrderRequestEndpoints.cs` for request/reply messaging.

---

All options are included as samples. To use a specific stack, copy the relevant files and update DI registration in `Program.cs` and `DependencyInjection.cs` as needed.

For more details, see the sample files in each folder.

# ⚙️ Template Parameters (Full Reference)

All parameters are configured in each template's `.template.config/template.json` and use `datatype: "choice"` with computed symbols:

| Parameter | Options | Default |
|-----------|---------|--------|
| `--DatabaseProvider` | SqlServer, PostgreSQL, MySQL, SQLite, InMemory | SqlServer |
| `--DataAccess` | EFCore, Dapper | EFCore |
| `--Mapper` | AutoMapper, Mapster | AutoMapper |
| `--Authentication` | JWT, OAuth2 | JWT |
| `--Logging` | Serilog, Default | Serilog |
| `--Caching` | HybridCache, Redis, InMemory, None | InMemory |
| `--TestingFramework` | xUnit, NUnit | xUnit |
| `--ApiStyle` | Controllers, MinimalApis | Controllers |
| `--Messaging` | RabbitMQ, AzureServiceBus, Kafka, None | None |
| `--Observability` | OpenTelemetry, None | None |
| `--Resilience` | true/false | false |
| `--UseSwagger` | true/false | true |
| `--UseHealthChecks` | true/false | true |
| `--IncludeDocker` | true/false | true |
| `--IncludeGitHubActions` | true/false | true |

Conditional code uses `<!--#if (UseEFCore) -->` in `.csproj` files and `//#if (UseSerilog)` in `.cs` files.

# 📥 How to Use This Template in Visual Studio

1. Install the template:
    ```shell
    cd templates/Microservice && dotnet new install .
    cd templates/ModularMonolith && dotnet new install .
    ```
    Or package as a NuGet `.nupkg` and install with `dotnet new install <path-to-nupkg>`
2. Open Visual Studio 2022/2026.
3. Go to **File → New → Project**.
4. Search for your template name (e.g., ".NET DDD Microservice Template").
5. Select it, configure stack options, and create your project.

Or use the command line:
```shell
dotnet new ddd-microservice -n MyProject --DataAccess EFCore --DatabaseProvider SqlServer --Authentication JWT
dotnet new ddd-modmonolith -n MyMonolith --DataAccess EFCore --DatabaseProvider PostgreSQL --Messaging RabbitMQ
```
Then open the generated solution in Visual Studio or VS Code.



