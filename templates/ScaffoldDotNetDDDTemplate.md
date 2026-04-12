# .NET 10 DDD Template Scaffold Prompt (Microservice & Modular Monolith)

## Overview

This prompt instructs **GitHub Copilot** to scaffold a **configurable .NET 10 DDD project template**.
It supports two DDD architecture variants: **Microservice** and **Modular Monolith**.
Each includes production-ready patterns for Clean Architecture, CQRS, Domain Events, Outbox, and Testing.

### References
- [Tutorial: Create a project template](https://learn.microsoft.com/en-us/dotnet/core/tutorials/cli-templates-create-project-template)
- [dotnet/templating](https://github.com/dotnet/templating)
- [Reference repo: dotnet-Template-WebAPI](https://github.com/pradeep3221/dotnet-Template-WebAPI)

---

## Goals

Generate a **.NET 10 DDD solution** with:
- **Two architecture variants** (Microservice or Modular Monolith)
- **Configurable technology stack** (ORM, database, mapper, auth, caching)
- **Full DDD patterns** (Aggregates, Value Objects, Domain Events, Repositories)
- **CQRS with MediatR** (Commands, Queries, Handlers, Validators)
- **Outbox Pattern** for reliable event publishing
- **Full testing setup** (unit, integration, functional)
- **Production-ready defaults** (logging, validation, DI, health checks, exception handling)

---

## Architecture Variants

### 1. Microservice (`ddd-microservice`)

**Best for:** Distributed systems, independent scaling, separate team ownership

**Structure:**
```
/src
├── BuildingBlocks/
│   ├── BuildingBlocks.Domain/
│   ├── BuildingBlocks.Application/
│   ├── BuildingBlocks.Infrastructure/
│   └── BuildingBlocks.Messaging/
├── Services/
│   └── Orders/
│       ├── Orders.API/
│       ├── Orders.Application/
│       ├── Orders.Domain/
│       └── Orders.Infrastructure/
/tests
├── Orders.UnitTests/
├── Orders.IntegrationTests/
└── Orders.FunctionalTests/
```

### 2. Modular Monolith (`ddd-modmonolith`)

**Best for:** Single deployment, evolving systems, module isolation within one codebase

**Structure:**
```
/src
├── BuildingBlocks/
│   ├── Application/
│   ├── Domain/
│   ├── Infrastructure/
│   └── Messaging/
├── Host/
│   └── Monolith.API/
├── Modules/
│   └── Orders/
│       ├── Orders.API/
│       ├── Orders.Application/
│       ├── Orders.Domain/
│       └── Orders.Infrastructure/
/tests
├── UnitTests/
├── IntegrationTests/
└── ModuleBoundaryTests/
```

---

## Configuration Options

At template instantiation time, **prompt the developer to choose**:

### Data Access
| Option | Description | Use Case |
|--------|-------------|----------|
| **Entity Framework Core** | Full ORM with migrations and repository pattern | Complex queries, relationships, rapid development |
| **Dapper** | Lightweight micro-ORM with manual SQL | High-performance, simple queries, fine-grained control |

### Database Provider
| Option | Description | Use Case |
|--------|-------------|----------|
| **SQL Server** | Microsoft SQL Server | Enterprise, Windows environments |
| **PostgreSQL** | Open-source, ACID-compliant | Cloud-native, cross-platform |
| **MySQL** | Popular open-source RDBMS | Web applications |
| **SQLite** | Embedded, file-based | Development, testing, small apps |
| **InMemory** | In-memory database | Testing, prototyping |

### Object Mapping
| Option | Description |
|--------|-------------|
| **AutoMapper** | Profile-based, convention-driven mapping |
| **Mapster** | Lightweight, code-first mapper with minimal config |

### Authentication
| Option | Description |
|--------|-------------|
| **JWT** | Stateless token-based authentication |
| **OAuth2 / OpenID Connect** | Via Azure AD or IdentityServer |

### Caching Strategy
| Option | Description |
|--------|-------------|
| **HybridCache** | .NET 10 L1+L2 cache |
| **Redis** | Distributed cache |
| **InMemory** | In-process cache |
| **None** | No caching |

### Messaging
| Option | Description |
|--------|-------------|
| **RabbitMQ** | MassTransit with RabbitMQ transport |
| **Azure Service Bus** | MassTransit with Azure Service Bus |
| **Kafka** | MassTransit with Kafka transport |
| **None** | No messaging |

### Observability
| Option | Description |
|--------|-------------|
| **OpenTelemetry** | Tracing, metrics, and logging |
| **None** | No observability |

### Testing Framework
| Option | Description |
|--------|-------------|
| **xUnit** | Modern, extensible testing framework |
| **NUnit** | Traditional, attribute-based testing |

### Always Included
- **FluentValidation** - Input validation
- **Serilog** - Structured logging
- **Swagger** - API documentation
- **Health Checks** - `/health` endpoint
- **Global Exception Middleware**

---

## Template Parameters

Each parameter becomes a `symbol` in `template.json` with `datatype: "choice"` or `"bool"`:

- `DatabaseProvider`: SqlServer | PostgreSQL | MySQL | SQLite | InMemory
- `DataAccess`: EFCore | Dapper
- `Mapper`: AutoMapper | Mapster
- `Authentication`: JWT | OAuth2
- `Logging`: Serilog | Default
- `Caching`: HybridCache | Redis | InMemory | None
- `TestingFramework`: xUnit | NUnit
- `ApiStyle`: Controllers | MinimalApis
- `Messaging`: RabbitMQ | AzureServiceBus | Kafka | None
- `Observability`: OpenTelemetry | None
- `Resilience`: true | false
- `UseSwagger`: true | false
- `UseHealthChecks`: true | false
- `IncludeDocker`: true | false
- `IncludeGitHubActions`: true | false

---

## Template Usage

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
# Microservice with defaults
dotnet new ddd-microservice -n MyOrderService

# Microservice with all options
dotnet new ddd-microservice -n MyOrderService \
  --DataAccess EFCore \
  --DatabaseProvider SqlServer \
  --Mapper AutoMapper \
  --Authentication JWT \
  --Caching HybridCache \
  --TestingFramework xUnit \
  --Messaging RabbitMQ \
  --Observability OpenTelemetry \
  --Resilience true \
  --IncludeDocker true \
  --IncludeGitHubActions true

# Modular Monolith with defaults
dotnet new ddd-modmonolith -n MyMonolithApp
```

---

## Developer Commands

```bash
# Build solution
dotnet build

# Run migrations (if EF Core)
dotnet ef database update

# Run API
dotnet run

# Run unit tests
dotnet test tests/Orders.UnitTests

# Run integration tests
dotnet test tests/Orders.IntegrationTests
```

Swagger: `https://localhost:5001/swagger`
Health check: `https://localhost:5001/health`

---

## Deliverables

- Two DDD architecture variants: Microservice and Modular Monolith
- Configurable stack: EF/Dapper, AutoMapper/Mapster, JWT/OAuth2
- Messaging: MassTransit with RabbitMQ, Azure Service Bus, or Kafka
- Observability: OpenTelemetry tracing, metrics, and logging
- Resilience: Polly v8 retry, circuit breaker, timeout
- Complete testing + fixtures setup
- Production-ready defaults (Serilog, Swagger, Docker, Health Checks)
- DDD patterns: Aggregates, Value Objects, Domain Events, Outbox
