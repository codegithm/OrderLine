using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Requests.Orders;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;
using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Application.UseCases.Orders
{
    public class AddLineItemsUseCase : IUseCase<AddLineItemsRequest, OrderDto>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<AddLineItemsUseCase> _logger;

        public AddLineItemsUseCase(
            IOrderRepository orderRepository,
            IMapper mapper,
            ILogger<AddLineItemsUseCase> logger)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<OrderDto>> ExecuteAsync(AddLineItemsRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Adding {Count} line items to order {OrderId}", 
                    request.LineItems?.Count ?? 0, request.OrderId);

                // Validate line items
                if (request.LineItems == null || request.LineItems.Count == 0)
                {
                    _logger.LogWarning("Add line items failed: No line items provided for order {OrderId}", request.OrderId);
                    return Result<OrderDto>.Failure("At least one line item is required.");
                }

                foreach (var li in request.LineItems)
                {
                    if (string.IsNullOrWhiteSpace(li.ProductSku))
                    {
                        _logger.LogWarning("Add line items failed: Product SKU is missing");
                        return Result<OrderDto>.Failure("Product SKU is required for all line items.");
                    }
                    if (li.Quantity <= 0)
                    {
                        _logger.LogWarning("Add line items failed: Invalid quantity {Quantity}", li.Quantity);
                        return Result<OrderDto>.Failure("Quantity must be greater than 0.");
                    }
                    if (li.UnitPrice < 0)
                    {
                        _logger.LogWarning("Add line items failed: Invalid unit price {UnitPrice}", li.UnitPrice);
                        return Result<OrderDto>.Failure("UnitPrice must be non-negative.");
                    }
                }

                var order = await _orderRepository.GetByIdWithLineItemsAsync(request.OrderId, cancellationToken);

                if (order == null)
                {
                    _logger.LogWarning("Add line items failed: Order {OrderId} not found", request.OrderId);
                    return Result<OrderDto>.Failure("Order not found.");
                }

                // Add new line items
                foreach (var li in request.LineItems)
                {
                    order.LineItems.Add(new OrderLineItem
                    {
                        Id = Guid.NewGuid(),
                        OrderId = order.Id,
                        ProductSku = li.ProductSku,
                        Quantity = li.Quantity,
                        UnitPrice = li.UnitPrice
                    });
                }

                // Recalculate total
                order.TotalAmount = order.LineItems.Sum(li => li.Quantity * li.UnitPrice);

                _orderRepository.Update(order);
                await _orderRepository.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Successfully added {Count} line items to order {OrderId}. New total: {Total} {Currency}",
                    request.LineItems.Count, order.Id, order.TotalAmount, order.CurrencyCode);

                var dto = _mapper.Map<OrderDto>(order);

                return Result<OrderDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding line items to order {OrderId}", request.OrderId);
                return Result<OrderDto>.Failure($"An error occurred while adding line items: {ex.Message}");
            }
        }
    }
}
