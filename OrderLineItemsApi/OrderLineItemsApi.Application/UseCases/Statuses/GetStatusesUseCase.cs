using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.UseCases.Statuses
{
    public class GetStatusesUseCase : IUseCase<List<OrderStatusDto>>
    {
        private readonly IOrderStatusRepository _statusRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetStatusesUseCase> _logger;

        public GetStatusesUseCase(
            IOrderStatusRepository statusRepository,
            IMapper mapper,
            ILogger<GetStatusesUseCase> logger)
        {
            _statusRepository = statusRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<List<OrderStatusDto>>> ExecuteAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting all active order statuses");

                var statuses = await _statusRepository.GetAllActiveAsync(cancellationToken);

                var dtos = _mapper.Map<List<OrderStatusDto>>(statuses);

                _logger.LogInformation("Retrieved {Count} order statuses", dtos.Count);

                return Result<List<OrderStatusDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order statuses");
                return Result<List<OrderStatusDto>>.Failure($"An error occurred while retrieving order statuses: {ex.Message}");
            }
        }
    }
}
