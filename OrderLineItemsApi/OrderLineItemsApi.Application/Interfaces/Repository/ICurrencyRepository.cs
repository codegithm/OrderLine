using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Application.Interfaces.Repository
{
    public interface ICurrencyRepository
    {
        Task<List<Currency>> GetAllActiveAsync(CancellationToken cancellationToken = default);
        Task<List<Currency>> GetByCountryCodeAsync(string countryCode, CancellationToken cancellationToken = default);
        Task<Currency?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    }
}
