using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.UseCases.Orders
{
    public class GetOrderByIdUseCase : IUseCase<Guid, OrderDto>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetOrderByIdUseCase> _logger;

        public GetOrderByIdUseCase(
            IOrderRepository orderRepository,
            IMapper mapper,
            ILogger<GetOrderByIdUseCase> logger)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<OrderDto>> ExecuteAsync(Guid orderId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting order by ID: {OrderId}", orderId);

                var order = await _orderRepository.GetByIdWithLineItemsAsync(orderId, cancellationToken);

                if (order == null)
                {
                    _logger.LogWarning("Order not found: {OrderId}", orderId);
                    return Result<OrderDto>.Failure("Order not found.");
                }

                var dto = _mapper.Map<OrderDto>(order);

                _logger.LogInformation("Order {OrderId} retrieved successfully", orderId);

                return Result<OrderDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order {OrderId}", orderId);
                return Result<OrderDto>.Failure($"An error occurred while retrieving the order: {ex.Message}");
            }
        }
    }
}
