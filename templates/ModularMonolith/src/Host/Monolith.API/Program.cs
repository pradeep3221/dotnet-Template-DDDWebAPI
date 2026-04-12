using BuildingBlocks.Application.Behaviors;
using FluentValidation;
using MediatR;
using Monolith.API.Startup.ExceptionHandling;
//#if (UseEFCore)
using Microsoft.EntityFrameworkCore;
using Modules.Orders.Orders.Infrastructure.Persistence;
using Modules.Orders.Orders.Domain.Repositories;
using Modules.Orders.Orders.Infrastructure.Persistence.Repositories;
//#endif
//#if (UseDapper)
using System.Data;
using Microsoft.Data.SqlClient;
using Modules.Orders.Orders.Domain.Repositories;
using Modules.Orders.Orders.Infrastructure.DataAccess;
//#endif
//#if (UseSerilog)
using Modules.Orders.Orders.Infrastructure.Logging;
//#endif
//#if (UseSwagger)
using Monolith.API.Startup.Swagger;
//#endif
//#if (UseHealthChecks)
using Monolith.API.Startup.HealthChecks;
//#endif
//#if (UseJWT)
using Modules.Orders.Orders.Infrastructure.Auth;
//#endif
//#if (UseOAuth2)
using Modules.Orders.Orders.Infrastructure.Auth;
//#endif
//#if (UseRedis)
using Modules.Orders.Orders.Infrastructure.Caching;
//#endif
//#if (UseInMemoryCache)
using Modules.Orders.Orders.Infrastructure.Caching;
//#endif
//#if (UseHybridCache)
using Modules.Orders.Orders.Infrastructure.Caching;
//#endif
//#if (UseRabbitMQ)
using Modules.Orders.Orders.Infrastructure.Messaging;
//#endif
//#if (UseKafka)
using Modules.Orders.Orders.Infrastructure.Messaging;
//#endif
//#if (UseApiStyleMinimalApis)
using Modules.Orders.Orders.API.Endpoints;
//#endif
using Monolith.API.Startup.Versioning;
using BuildingBlocks.Messaging;
using Modules.Orders.Orders.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

// --- Logging ---
//#if (UseSerilog)
builder.AddSerilogLogging();
//#else
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
//#endif

// --- MediatR + Validation ---
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(
        typeof(Modules.Orders.Orders.Application.Commands.CreateOrder.CreateOrderCommand).Assembly));

builder.Services.AddValidatorsFromAssembly(
    typeof(Modules.Orders.Orders.Application.Commands.CreateOrder.Validator).Assembly);

builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// --- Data Access ---
//#if (UseEFCore)
//#if (UseSqlServer)
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//#endif
//#if (UsePostgreSQL)
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
//#endif
//#if (UseMySQL)
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))));
//#endif
//#if (UseSQLite)
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
//#endif
//#if (UseInMemoryDb)
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseInMemoryDatabase("ModularMonolithDb"));
//#endif
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
//#endif

//#if (UseDapper)
builder.Services.AddScoped<IDbConnection>(_ =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IOrderRepository, DapperOrderRepository>();
//#endif

// --- Authentication ---
//#if (UseJWT)
builder.Services.AddJwtAuth(builder.Configuration);
//#endif
//#if (UseOAuth2)
builder.Services.AddOAuth(builder.Configuration);
//#endif

// --- Caching ---
//#if (UseRedis)
builder.Services.AddRedisCache(builder.Configuration);
//#endif
//#if (UseInMemoryCache)
builder.Services.AddInMemoryCache();
//#endif
//#if (UseHybridCache)
builder.Services.AddHybridCache();
//#endif

// --- Messaging ---
//#if (UseRabbitMQ)
builder.Services.AddRabbitMq(builder.Configuration);
//#endif
//#if (UseKafka)
builder.Services.AddKafka(builder.Configuration);
//#endif
builder.Services.AddScoped<IIntegrationEventBus, OrderProducer>();

// --- API ---
builder.Services.AddApiVersioningConfig();

//#if (UseApiStyleControllers)
builder.Services.AddControllers();
//#endif

//#if (UseSwagger)
builder.Services.AddSwagger();
//#endif

//#if (UseHealthChecks)
builder.Services.AddHealthChecksConfig(builder.Configuration);
//#endif

//#if (UseObservability)
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddConsoleExporter())
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddConsoleExporter());
//#endif

var app = builder.Build();

// --- Middleware ---
app.UseMiddleware<ExceptionMiddleware>();

//#if (UseSwagger)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Modular Monolith API v1"));
}
//#endif

app.UseHttpsRedirection();

//#if (UseJWT || UseOAuth2)
app.UseAuthentication();
app.UseAuthorization();
//#endif

//#if (UseApiStyleControllers)
app.MapControllers();
//#endif

//#if (UseApiStyleMinimalApis)
app.MapOrdersEndpoints();
//#endif

//#if (UseHealthChecks)
app.MapHealthChecks("/health");
//#endif

app.Run();

public partial class Program { }
