using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Application.Interfaces.UseCases;
using OrderLineItemsApi.Application.Requests.Currencies;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.UseCases.Currencies
{
    public class GetCurrenciesUseCase : IUseCase<GetCurrenciesRequest, List<CurrencyDto>>
    {
        private readonly ICurrencyRepository _currencyRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCurrenciesUseCase> _logger;

        public GetCurrenciesUseCase(
            ICurrencyRepository currencyRepository,
            IMapper mapper,
            ILogger<GetCurrenciesUseCase> logger)
        {
            _currencyRepository = currencyRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<List<CurrencyDto>>> ExecuteAsync(GetCurrenciesRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting currencies. CountryCode filter: {CountryCode}", request.CountryCode ?? "None");

                var currencies = string.IsNullOrWhiteSpace(request.CountryCode)
                    ? await _currencyRepository.GetAllActiveAsync(cancellationToken)
                    : await _currencyRepository.GetByCountryCodeAsync(request.CountryCode, cancellationToken);

                var dtos = _mapper.Map<List<CurrencyDto>>(currencies);

                _logger.LogInformation("Retrieved {Count} currencies", dtos.Count);

                return Result<List<CurrencyDto>>.Success(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving currencies");
                return Result<List<CurrencyDto>>.Failure($"An error occurred while retrieving currencies: {ex.Message}");
            }
        }
    }
}
