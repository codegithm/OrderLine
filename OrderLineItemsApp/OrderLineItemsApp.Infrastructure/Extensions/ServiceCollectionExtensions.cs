using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderLineItemsApp.Application.Interfaces;
using OrderLineItemsApp.Infrastructure.Http;
using OrderLineItemsApp.Infrastructure.Messaging;
using OrderLineItemsApp.Infrastructure.Persistence;
using OrderLineItemsApp.Infrastructure.Repositories;

namespace OrderLineItemsApp.Infrastructure.Extensions
{
    /// <summary>
    /// Extension methods for registering Infrastructure services
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds Infrastructure layer services to the dependency injection container
        /// </summary>
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Database Context
            services.AddDbContext<WorkerDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null)));

            // RabbitMQ Configuration
            services.Configure<RabbitMQSettings>(
                configuration.GetSection("RabbitMQ"));

            // Order API Configuration
            services.Configure<OrderApiSettings>(
                configuration.GetSection("OrderApi"));

            // HTTP Client for Order API
            services.AddHttpClient<IOrderApiClient, OrderApiClient>((serviceProvider, client) =>
            {
                var settings = configuration.GetSection("OrderApi").Get<OrderApiSettings>() ?? new OrderApiSettings();
                client.BaseAddress = new Uri(settings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
                client.DefaultRequestHeaders.Add("User-Agent", "OrderLineItemsApp.Worker/1.0");
            });

            // Repositories
            services.AddScoped<IProcessedMessageRepository, ProcessedMessageRepository>();

            return services;
        }
    }
}
