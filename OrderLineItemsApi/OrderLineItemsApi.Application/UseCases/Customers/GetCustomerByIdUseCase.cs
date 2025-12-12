using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.UseCases.Customers
{
    public class GetCustomerByIdUseCase : IUseCase<Guid, CustomerDto>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCustomerByIdUseCase> _logger;

        public GetCustomerByIdUseCase(
            ICustomerRepository customerRepository,
            IMapper mapper,
            ILogger<GetCustomerByIdUseCase> logger)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<CustomerDto>> ExecuteAsync(Guid customerId, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting customer by ID: {CustomerId}", customerId);

                var customer = await _customerRepository.GetByIdAsync(customerId, cancellationToken);

                if (customer == null)
                {
                    _logger.LogWarning("Customer not found: {CustomerId}", customerId);
                    return Result<CustomerDto>.Failure("Customer not found.");
                }

                var dto = _mapper.Map<CustomerDto>(customer);

                _logger.LogInformation("Customer {CustomerId} retrieved successfully", customerId);

                return Result<CustomerDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving customer {CustomerId}", customerId);
                return Result<CustomerDto>.Failure($"An error occurred while retrieving the customer: {ex.Message}");
            }
        }
    }
}
