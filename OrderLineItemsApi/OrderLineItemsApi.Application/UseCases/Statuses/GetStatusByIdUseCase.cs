using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.UseCases.Statuses
{
    public class GetStatusByIdUseCase : IUseCase<int, OrderStatusDto>
    {
        private readonly IOrderStatusRepository _statusRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetStatusByIdUseCase> _logger;

        public GetStatusByIdUseCase(
            IOrderStatusRepository statusRepository,
            IMapper mapper,
            ILogger<GetStatusByIdUseCase> logger)
        {
            _statusRepository = statusRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<OrderStatusDto>> ExecuteAsync(int statusId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting status by ID: {StatusId}", statusId);

                var status = await _statusRepository.GetByIdAsync(statusId, cancellationToken);

                if (status == null)
                {
                    _logger.LogWarning("Status not found: {StatusId}", statusId);
                    return Result<OrderStatusDto>.Failure("Status not found.");
                }

                var dto = _mapper.Map<OrderStatusDto>(status);

                _logger.LogInformation("Status {StatusId} retrieved successfully", statusId);

                return Result<OrderStatusDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving status {StatusId}", statusId);
                return Result<OrderStatusDto>.Failure($"An error occurred while retrieving the status: {ex.Message}");
            }
        }
    }
}
