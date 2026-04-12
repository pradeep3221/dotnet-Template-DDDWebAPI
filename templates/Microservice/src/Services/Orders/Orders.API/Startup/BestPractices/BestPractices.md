# Best Practices

## Architecture
- Follow **Clean Architecture**: Domain → Application → Infrastructure → API (dependencies point inward)
- Keep controllers thin; business logic lives in **Application handlers** and **Domain aggregates**
- Use **CQRS**: separate command and query models via MediatR
- Return `Result<T>` from handlers instead of throwing exceptions for expected failures

## Domain-Driven Design
- Enforce invariants inside **Aggregate Roots** (e.g., `Order.Confirm()` checks state)
- Use **Value Objects** for typed IDs and domain primitives (`OrderId`, `Money`)
- Raise **Domain Events** from aggregates; handle side effects in separate handlers
- Repositories operate on aggregates, never on child entities directly
- Use the **Outbox Pattern** for reliable domain event publishing

## API Design
- Follow **REST conventions**: POST returns 201 + Location header, PUT returns 204, DELETE returns 204
- Return **RFC 7807 ProblemDetails** for all error responses
- **Version your APIs** (URL segment: `/api/v1/orders`)
- Validate all inputs with **FluentValidation** in the MediatR pipeline
- Document with **Swagger/OpenAPI**

## Code Quality
- Use modern C# features (records, primary constructors, pattern matching, file-scoped namespaces)
- Use **dependency injection** everywhere; no `new` for services
- Write unit tests for domain logic, integration tests for API endpoints
- Monitor `/health` endpoints in production
- Containerize with Docker; use CI/CD for automated builds and tests
