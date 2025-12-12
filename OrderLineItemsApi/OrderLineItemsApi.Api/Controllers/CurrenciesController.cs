using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderLineItemsApi.Application.Requests.Currencies;
using OrderLineItemsApi.Application.UseCases.Currencies;

namespace OrderLineItemsApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CurrenciesController : BaseController
    {
        private readonly GetCurrenciesUseCase _getCurrenciesUseCase;
        private readonly GetCurrencyByCodeUseCase _getCurrencyByCodeUseCase;

        public CurrenciesController(
            GetCurrenciesUseCase getCurrenciesUseCase,
            GetCurrencyByCodeUseCase getCurrencyByCodeUseCase)
        {
            _getCurrenciesUseCase = getCurrenciesUseCase;
            _getCurrencyByCodeUseCase = getCurrencyByCodeUseCase;
        }

        /// <summary>
        /// Get all SADC currencies
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? countryCode = null, CancellationToken cancellationToken = default)
        {
            var result = await _getCurrenciesUseCase.ExecuteAsync(new GetCurrenciesRequest
            {
                CountryCode = countryCode
            }, cancellationToken);

            return HandleResult(result);
        }

        /// <summary>
        /// Get a specific currency by code (e.g., ZAR, BWP)
        /// </summary>
        [HttpGet("{code}")]
        public async Task<IActionResult> GetByCode(string code, CancellationToken cancellationToken)
        {
            var result = await _getCurrencyByCodeUseCase.ExecuteAsync(code, cancellationToken);
            return HandleResult(result);
        }
    }
}
