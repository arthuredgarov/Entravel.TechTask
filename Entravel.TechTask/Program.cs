using Entravel.TechTask;
using Entravel.TechTask.DataAccess;
using Entravel.TechTask.Extensions;
using Entravel.TechTask.Handlers;
using Entravel.TechTask.Infrastructure;
using Entravel.TechTask.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<RabbitOptions>(builder.Configuration.GetSection(RabbitOptions.SectionName));

builder.Services.AddDbContext<OrderDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHealthChecks().AddCheck("self", () => HealthCheckResult.Healthy());

builder.Services.AddSingleton<IOrderQueuePublisher, RabbitOrderQueuePublisher>();
builder.Services.AddHostedService<OrderProcessingWorker>();

builder.Services.AddSingleton<OrderMetrics>();

builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.WriteIndented = true);

var app = builder.Build();

await EnsureDatabaseMigratedAsync(app.Services);

app.UseSwagger();
app.UseSwaggerUI();

app.MapHealthChecks("/health");

app.MapPost("/api/orders", OrdersHandler.CreateAsync)
   .WithName("CreateOrder")
   .WithTags("Orders");

app.MapGet(
        "/api/orders/{orderId:guid}", OrdersHandler.GetAsync)
    .WithName("GetOrder")
    .WithTags("Orders");

app.MapGet("/metrics", (OrderMetrics metrics) => Results.Ok(new { metrics.ProcessedOrders }))
   .WithTags("Metrics");

app.Run();

/// <summary>
/// Migrates the database and seeds inventory data.
/// </summary>
/// <param name="services">
/// The application services.
/// </param>
/// <returns>
/// A task that represents the asynchronous operation.
/// </returns>
static async Task EnsureDatabaseMigratedAsync(IServiceProvider services)
{
    await using var scope = services.CreateAsyncScope();

    var context = scope.ServiceProvider.GetRequiredService<OrderDbContext>();

    await context.Database.MigrateAsync();

    await context.SeedDataAsync();
}