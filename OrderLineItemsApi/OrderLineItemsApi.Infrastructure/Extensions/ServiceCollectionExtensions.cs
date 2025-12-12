using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Infrastructure.Messaging;
using OrderLineItemsApi.Infrastructure.Persistance;
using OrderLineItemsApi.Infrastructure.Persistance.Repositories;
using OrderLineItemsApi.Infrastructure.Persistance.Seeding;

namespace OrderLineItemsApi.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null))
                    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                    .ConfigureWarnings(warnings => warnings.Log(
                        (Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning, Microsoft.Extensions.Logging.LogLevel.Warning))));

            // Database Seeder
            services.AddScoped<DatabaseSeeder>();

            // Repositories
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IOrderStatusRepository, OrderStatusRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICurrencyRepository, CurrencyRepository>();
            services.AddScoped<IOutboxRepository, OutboxRepository>();

            // SADC Validator
            services.AddSingleton<ISadcCurrencyValidator, SadcCurrencyValidator>();

            // RabbitMQ Configuration
            services.Configure<RabbitMQSettings>(
                configuration.GetSection("RabbitMQ"));
            services.AddSingleton<IMessagePublisher, RabbitMQPublisher>();

            // Background service for outbox processing
            services.AddHostedService<OutboxProcessorService>();

            return services;
        }
    }
}
