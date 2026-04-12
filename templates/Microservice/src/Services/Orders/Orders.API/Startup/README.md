# Startup Configuration

This folder contains production-ready startup configurations wired into `Program.cs` via extension methods.

| File | Description |
|------|-------------|
| `ExceptionHandling/ExceptionMiddleware.cs` | RFC 7807 ProblemDetails middleware (maps domain exceptions to HTTP status codes) |
| `Swagger/SwaggerConfig.cs` | Swagger/OpenAPI with JWT Bearer security definition |
| `HealthChecks/HealthChecksConfig.cs` | Conditional health probes for SQL, Redis (`/health`) |
| `Versioning/ApiVersioningConfig.cs` | API versioning via URL segment + header |
| `Validation/` | FluentValidation request validators |
| `BestPractices/` | Architecture and coding guidelines |

All configurations are auto-included in `Program.cs` by the `dotnet new` template engine based on selected options.
