using OrderLineItemsApp.Application.Interfaces;
using OrderLineItemsApp.Application.Services;
using OrderLineItemsApp.Infrastructure.Extensions;
using OrderLineItemsApp.Worker.Services;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "OrderLineItemsApp.Worker")
    .WriteTo.Console()
    .WriteTo.File("logs/worker-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Services.AddSerilog();

// Add Infrastructure services
builder.Services.AddInfrastructureServices(builder.Configuration);

// Application Services
builder.Services.AddScoped<IOrderProcessor, OrderProcessor>();

// Worker Services
builder.Services.AddHostedService<OrderConsumerWorker>();

var host = builder.Build();

try
{
    Log.Information("Starting OrderLineItemsApp.Worker");
    
    // Apply migrations if enabled (controlled by APPLY_MIGRATIONS env var)
    await host.ApplyMigrationsAsync(Log.Logger);

    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Worker terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
