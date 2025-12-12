using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Requests.Customers;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.UseCases.Customers
{
    public class GetCustomersUseCase : IUseCase<GetCustomersRequest, PagedResult<CustomerDto>>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCustomersUseCase> _logger;

        public GetCustomersUseCase(
            ICustomerRepository customerRepository,
            IMapper mapper,
            ILogger<GetCustomersUseCase> logger)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<PagedResult<CustomerDto>>> ExecuteAsync(GetCustomersRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting customers - Page: {Page}, PageSize: {PageSize}, Search: {Search}",
                    request.Page, request.PageSize, request.Search);

                var page = request.Page < 1 ? 1 : request.Page;
                var pageSize = request.PageSize < 1 ? 20 : Math.Min(request.PageSize, 100);

                var (items, totalCount) = await _customerRepository.GetPagedAsync(
                    request.Search,
                    page,
                    pageSize,
                    cancellationToken);

                var dtos = _mapper.Map<List<CustomerDto>>(items);

                var result = PagedResult<CustomerDto>.Create(dtos, totalCount, page, pageSize);

                _logger.LogInformation("Retrieved {Count} customers out of {Total}", dtos.Count, totalCount);

                return Result<PagedResult<CustomerDto>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving customers");
                return Result<PagedResult<CustomerDto>>.Failure($"An error occurred while retrieving customers: {ex.Message}");
            }
        }
    }
}
