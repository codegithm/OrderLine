using AutoMapper;
using OrderLineItemsApi.Domain.Aggregates;
using OrderLineItemsApi.Domain.Dtos;
using OrderLineItemsApi.Domain.Entities;
using OrderLineItemsApi.Domain.Events;

namespace OrderLineItemsApi.Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // OrderAggregate to Order mapping
            CreateMap<OrderAggregate, Order>()
                .ForMember(dest => dest.LineItems, opt => opt.MapFrom(src => src.LineItems))
                .ForMember(dest => dest.Customer, opt => opt.Ignore())
                .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

            // Order mappings
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
            
            CreateMap<OrderDto, Order>()
                .ForMember(dest => dest.Status, opt => opt.Ignore()) // Status should be set explicitly
                .ForMember(dest => dest.Customer, opt => opt.Ignore())
                .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

            // OrderLineItem mappings
            CreateMap<OrderLineItem, OrderLineItemDto>();
            CreateMap<OrderLineItemDto, OrderLineItem>()
                .ForMember(dest => dest.Order, opt => opt.Ignore());

            // Customer mappings
            CreateMap<Customer, CustomerDto>();
            CreateMap<CustomerDto, Customer>()
                .ForMember(dest => dest.Orders, opt => opt.Ignore());

            // Product mappings
            CreateMap<Product, ProductDto>();
            CreateMap<ProductDto, Product>()
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // Currency mappings
            CreateMap<Currency, CurrencyDto>();
            CreateMap<CurrencyDto, Currency>()
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // OrderStatus mappings
            CreateMap<OrderStatus, OrderStatusDto>();
            CreateMap<OrderStatusDto, OrderStatus>()
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // Order to OrderCreatedEvent mapping
            CreateMap<Order, OrderCreatedEvent>()
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CreatedAtUtc, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.CorrelationId, opt => opt.MapFrom(_ => Guid.NewGuid().ToString()));

            CreateMap<OrderLineItem, OrderLineItemEvent>();
        }
    }
}
