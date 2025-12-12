using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using OrderLineItemsApi.Application.Profiles;
using OrderLineItemsApi.Application.UseCases.Currencies;
using OrderLineItemsApi.Application.UseCases.Customers;
using OrderLineItemsApi.Application.UseCases.Orders;
using OrderLineItemsApi.Application.UseCases.Products;
using OrderLineItemsApi.Application.UseCases.Statuses;

namespace OrderLineItemsApi.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // AutoMapper
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
            services.AddSingleton(mapperConfig.CreateMapper());

            // Use Cases - Orders
            services.AddScoped<GetOrderByIdUseCase>();
            services.AddScoped<GetOrdersUseCase>();
            services.AddScoped<CreateOrderUseCase>();
            services.AddScoped<AddLineItemsUseCase>();
            services.AddScoped<UpdateOrderStatusUseCase>();

            // Use Cases - Customers
            services.AddScoped<GetCustomersUseCase>();
            services.AddScoped<GetCustomerByIdUseCase>();
            services.AddScoped<CreateCustomerUseCase>();

            // Use Cases - Statuses
            services.AddScoped<GetStatusesUseCase>();
            services.AddScoped<GetStatusByIdUseCase>();

            // Use Cases - Products
            services.AddScoped<GetProductsUseCase>();
            services.AddScoped<GetProductByIdUseCase>();
            services.AddScoped<GetProductBySkuUseCase>();

            // Use Cases - Currencies
            services.AddScoped<GetCurrenciesUseCase>();
            services.AddScoped<GetCurrencyByCodeUseCase>();

            return services;
        }
    }
}
