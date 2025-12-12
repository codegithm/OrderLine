using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Requests.Orders;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;
using OrderLineItemsApi.Domain.Enums;

namespace OrderLineItemsApi.Application.UseCases.Orders
{
    public class UpdateOrderStatusUseCase : IUseCase<UpdateOrderStatusRequest, OrderDto>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateOrderStatusUseCase> _logger;

        public UpdateOrderStatusUseCase(
            IOrderRepository orderRepository,
            IMapper mapper,
            ILogger<UpdateOrderStatusUseCase> logger)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<OrderDto>> ExecuteAsync(UpdateOrderStatusRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Updating order {OrderId} status to {Status}", 
                    request.OrderId, request.Status);

                // Validate status
                if (string.IsNullOrWhiteSpace(request.Status))
                {
                    _logger.LogWarning("Update order status failed: Status is required");
                    return Result<OrderDto>.Failure("Status is required.");
                }

                if (!Enum.TryParse<OrderStatusEnum>(request.Status, true, out var statusEnum))
                {
                    _logger.LogWarning("Update order status failed: Invalid status {Status}", request.Status);
                    return Result<OrderDto>.Failure($"Invalid status: {request.Status}. Valid statuses are: {string.Join(", ", Enum.GetNames<OrderStatusEnum>())}");
                }

                var order = await _orderRepository.GetByIdWithLineItemsAsync(request.OrderId, cancellationToken);

                if (order == null)
                {
                    _logger.LogWarning("Update order status failed: Order {OrderId} not found", request.OrderId);
                    return Result<OrderDto>.Failure("Order not found.");
                }

                // Update status
                order.Status = statusEnum;

                _orderRepository.Update(order);
                await _orderRepository.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Successfully updated order {OrderId} status to {Status}", 
                    request.OrderId, request.Status);

                var dto = _mapper.Map<OrderDto>(order);
                return Result<OrderDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId} status", request.OrderId);
                return Result<OrderDto>.Failure($"An error occurred while updating order status: {ex.Message}");
            }
        }
    }
}
