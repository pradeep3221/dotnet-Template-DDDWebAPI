using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Orders.API.Startup.ExceptionHandling;
using Orders.API.Startup.Versioning;
using Orders.Application.Abstractions;
using Orders.Application.Behaviors;
using Orders.Infrastructure.Persistence;
using Orders.Infrastructure.Persistence.Repositories;
//#if (UseSwagger)
using Orders.API.Startup.Swagger;
//#endif
//#if (UseHealthChecks)
using Orders.API.Startup.HealthChecks;
//#endif
//#if (UseSerilog)
using Orders.Infrastructure.Logging;
//#endif
//#if (UseJWT)
using Orders.Infrastructure.Auth;
//#endif
//#if (UseOAuth2)
using Orders.Infrastructure.Auth;
//#endif
//#if (UseControllers)
//#endif
//#if (UseMinimalApis)
using Orders.API.Endpoints;
//#endif

var builder = WebApplication.CreateBuilder(args);

// --- Core Services ---
builder.Services.AddProblemDetails();

//#if (UseControllers)
builder.Services.AddControllers();
//#endif
//#if (UseMinimalApis)
builder.Services.AddEndpointsApiExplorer();
//#endif

// --- API Versioning ---
builder.Services.AddApiVersioningConfig();

// --- MediatR + Validation Pipeline ---
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Orders.Application.Commands.CreateOrder.CreateOrderCommand).Assembly));
builder.Services.AddValidatorsFromAssembly(typeof(Orders.Application.Commands.CreateOrder.CreateOrderValidator).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(BuildingBlocks.Application.Behaviors.ValidationBehavior<,>));

// --- Persistence ---
//#if (UseEFCore)
builder.Services.AddDbContext<OrdersDbContext>(options =>
{
//#if (UseSqlServer)
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
//#endif
//#if (UsePostgreSQL)
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
//#endif
//#if (UseMySQL)
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection")));
//#endif
//#if (UseSQLite)
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
//#endif
//#if (UseInMemory)
    options.UseInMemoryDatabase("OrdersDb");
//#endif
});
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
//#endif

// --- Swagger ---
//#if (UseSwagger)
builder.Services.AddSwagger();
//#endif

// --- Health Checks ---
//#if (UseHealthChecks)
builder.Services.AddHealthChecksConfig(builder.Configuration);
//#endif

// --- Logging ---
//#if (UseSerilog)
builder.AddSerilogLogging();
//#endif
//#if (UseDefaultLogging)
Orders.Infrastructure.Logging.NetLoggingConfig.AddDefaultLogging(builder);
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
Orders.Infrastructure.Caching.RedisCacheConfig.AddRedisCache(builder.Services, builder.Configuration);
//#endif
//#if (UseInMemoryCache)
Orders.Infrastructure.Caching.InMemoryCacheConfig.AddInMemoryCache(builder.Services);
//#endif
//#if (UseHybridCache)
Orders.Infrastructure.Caching.HybridCacheConfig.AddHybridCache(builder.Services);
//#endif

// --- Messaging ---
//#if (UseRabbitMQ)
Orders.Infrastructure.Messaging.MassTransitRabbitMqConfig.AddRabbitMq(builder.Services, builder.Configuration);
//#endif
//#if (UseKafka)
Orders.Infrastructure.Messaging.MassTransitKafkaConfig.AddKafka(builder.Services, builder.Configuration);
//#endif

// --- CORS ---
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// --- Middleware Pipeline ---
app.UseMiddleware<ExceptionMiddleware>();

//#if (UseSwagger)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Orders API v1"));
}
//#endif

app.UseHttpsRedirection();
app.UseCors();

//#if (UseJWT || UseOAuth2)
app.UseAuthentication();
app.UseAuthorization();
//#endif

//#if (UseControllers)
app.MapControllers();
//#endif

//#if (UseMinimalApis)
app.MapOrderEndpoints();
//#endif

//#if (UseHealthChecks)
app.MapHealthChecks("/health");
//#endif

app.Run();

// Make the implicit Program class public for integration testing
public partial class Program;
