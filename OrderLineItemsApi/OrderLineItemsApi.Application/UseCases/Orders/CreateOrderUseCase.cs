using System.Text.Json;
using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Requests.Orders;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Aggregates;
using OrderLineItemsApi.Domain.Dtos;
using OrderLineItemsApi.Domain.Entities;
using OrderLineItemsApi.Domain.Events;

namespace OrderLineItemsApi.Application.UseCases.Orders
{
    public class CreateOrderUseCase : IUseCase<CreateOrderRequest, OrderDto>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOutboxRepository _outboxRepository;
        private readonly ISadcCurrencyValidator _sadcValidator;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateOrderUseCase> _logger;

        public CreateOrderUseCase(
            IOrderRepository orderRepository,
            ICustomerRepository customerRepository,
            IOutboxRepository outboxRepository,
            ISadcCurrencyValidator sadcValidator,
            IMapper mapper,
            ILogger<CreateOrderUseCase> logger)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _outboxRepository = outboxRepository;
            _sadcValidator = sadcValidator;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<OrderDto>> ExecuteAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Creating order for customer {CustomerId}", request.CustomerId);

                // Validate line items
                if (request.LineItems == null || request.LineItems.Count == 0)
                {
                    _logger.LogWarning("Order creation failed: No line items provided");
                    return Result<OrderDto>.Failure("Order must contain at least one line item.");
                }

                foreach (var li in request.LineItems)
                {
                    if (li.Quantity <= 0)
                    {
                        _logger.LogWarning("Order creation failed: Invalid quantity {Quantity}", li.Quantity);
                        return Result<OrderDto>.Failure("Quantity must be greater than 0.");
                    }
                    if (li.UnitPrice < 0)
                    {
                        _logger.LogWarning("Order creation failed: Invalid unit price {UnitPrice}", li.UnitPrice);
                        return Result<OrderDto>.Failure("UnitPrice must be non-negative.");
                    }
                }

                // SADC country/currency validation
                var customerCountry = request.CustomerId != Guid.Empty
                    ? await _customerRepository.GetCountryCodeAsync(request.CustomerId, cancellationToken) ?? string.Empty
                    : string.Empty;

                if (!_sadcValidator.IsValidPair(customerCountry, request.CurrencyCode))
                {
                    _logger.LogWarning("Order creation failed: Invalid SADC country/currency pair. Country: {Country}, Currency: {Currency}",
                        customerCountry, request.CurrencyCode);
                    return Result<OrderDto>.Failure("Invalid country and currency pairing for SADC.");
                }

                // Use domain aggregate to enforce rules and compute totals
                var aggregate = new OrderAggregate(
                    request.CustomerId,
                    string.IsNullOrWhiteSpace(request.CurrencyCode) ? "ZAR" : request.CurrencyCode);

                foreach (var li in request.LineItems)
                {
                    aggregate.AddLineItem(li.ProductSku, li.Quantity, li.UnitPrice);
                }

                var order = _mapper.Map<Order>(aggregate);

                var orderCreatedEvent = _mapper.Map<OrderCreatedEvent>(order);

                var outboxMessage = new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    AggregateType = "Order",
                    AggregateId = order.Id,
                    Type = "OrderCreated",
                    Payload = JsonSerializer.Serialize(orderCreatedEvent),
                    OccurredAtUtc = DateTime.UtcNow
                };

                await _orderRepository.AddAsync(order, cancellationToken);
                await _outboxRepository.AddAsync(outboxMessage, cancellationToken);
                await _orderRepository.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Order {OrderId} created successfully with {ItemCount} items. Total: {Total} {Currency}",
                    order.Id, order.LineItems.Count, order.TotalAmount, order.CurrencyCode);

                var dto = _mapper.Map<OrderDto>(order);

                return Result<OrderDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order for customer {CustomerId}", request.CustomerId);
                return Result<OrderDto>.Failure($"An error occurred while creating the order: {ex.Message}");
            }
        }
    }
}
