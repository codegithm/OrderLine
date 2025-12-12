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
    public class GetOrdersUseCase : IUseCase<GetOrdersRequest, PagedResult<OrderDto>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetOrdersUseCase> _logger;

        public GetOrdersUseCase(
            IOrderRepository orderRepository,
            IMapper mapper,
            ILogger<GetOrdersUseCase> logger)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<PagedResult<OrderDto>>> ExecuteAsync(GetOrdersRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting orders - Page: {Page}, PageSize: {PageSize}, CustomerId: {CustomerId}, Status: {Status}",
                    request.Page, request.PageSize, request.CustomerId, request.Status);

                var page = request.Page < 1 ? 1 : request.Page;
                var pageSize = request.PageSize < 1 ? 20 : Math.Min(request.PageSize, 100);

                OrderStatusEnum? statusFilter = null;
                if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<OrderStatusEnum>(request.Status, true, out var parsedStatus))
                {
                    statusFilter = parsedStatus;
                }

                var (items, totalCount) = await _orderRepository.GetPagedAsync(
                    request.CustomerId,
                    statusFilter,
                    page,
                    pageSize,
                    request.Sort,
                    cancellationToken);

                var dtos = _mapper.Map<List<OrderDto>>(items);

                var result = PagedResult<OrderDto>.Create(dtos, totalCount, page, pageSize);

                _logger.LogInformation("Retrieved {Count} orders out of {Total}", dtos.Count, totalCount);

                return Result<PagedResult<OrderDto>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders");
                return Result<PagedResult<OrderDto>>.Failure($"An error occurred while retrieving orders: {ex.Message}");
            }
        }
    }
}
