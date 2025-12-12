using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.UseCases.Currencies
{
    public class GetCurrencyByCodeUseCase : IUseCase<string, CurrencyDto>
    {
        private readonly ICurrencyRepository _currencyRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCurrencyByCodeUseCase> _logger;

        public GetCurrencyByCodeUseCase(
            ICurrencyRepository currencyRepository,
            IMapper mapper,
            ILogger<GetCurrencyByCodeUseCase> logger)
        {
            _currencyRepository = currencyRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<CurrencyDto>> ExecuteAsync(string code, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting currency by code: {Code}", code);

                if (string.IsNullOrWhiteSpace(code))
                {
                    _logger.LogWarning("Get currency failed: Code is required");
                    return Result<CurrencyDto>.Failure("Currency code is required.");
                }

                var currency = await _currencyRepository.GetByCodeAsync(code, cancellationToken);

                if (currency == null)
                {
                    _logger.LogWarning("Currency not found: {Code}", code);
                    return Result<CurrencyDto>.Failure("Currency not found.");
                }

                var dto = _mapper.Map<CurrencyDto>(currency);

                _logger.LogInformation("Currency {Code} retrieved successfully", code);

                return Result<CurrencyDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving currency {Code}", code);
                return Result<CurrencyDto>.Failure($"An error occurred while retrieving the currency: {ex.Message}");
            }
        }
    }
}
