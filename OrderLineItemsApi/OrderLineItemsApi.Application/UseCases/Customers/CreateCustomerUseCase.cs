using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Requests.Customers;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;
using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Application.UseCases.Customers
{
    public class CreateCustomerUseCase : IUseCase<CreateCustomerRequest, CustomerDto>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ISadcCurrencyValidator _sadcValidator;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateCustomerUseCase> _logger;

        public CreateCustomerUseCase(
            ICustomerRepository customerRepository,
            ISadcCurrencyValidator sadcValidator,
            IMapper mapper,
            ILogger<CreateCustomerUseCase> logger)
        {
            _customerRepository = customerRepository;
            _sadcValidator = sadcValidator;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<CustomerDto>> ExecuteAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Creating customer with email: {Email}", request.Email);

                // Validate country code
                if (string.IsNullOrWhiteSpace(request.CountryCode) ||
                    !_sadcValidator.GetAllowedPairs().ContainsKey(request.CountryCode.ToUpperInvariant()))
                {
                    _logger.LogWarning("Customer creation failed: Invalid country code {CountryCode}", request.CountryCode);
                    return Result<CustomerDto>.Failure("CountryCode must be a valid SADC ISO 3166-1 alpha-2 code.");
                }

                var customer = new Customer
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    Email = request.Email,
                    CountryCode = request.CountryCode.ToUpperInvariant(),
                    CreatedAt = DateTime.UtcNow
                };

                await _customerRepository.AddAsync(customer, cancellationToken);
                await _customerRepository.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Customer {CustomerId} created successfully", customer.Id);

                var dto = _mapper.Map<CustomerDto>(customer);

                return Result<CustomerDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer with email: {Email}", request.Email);
                return Result<CustomerDto>.Failure($"An error occurred while creating the customer: {ex.Message}");
            }
        }
    }
}
