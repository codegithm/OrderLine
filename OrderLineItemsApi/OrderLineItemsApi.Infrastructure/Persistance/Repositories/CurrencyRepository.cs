using Microsoft.EntityFrameworkCore;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Infrastructure.Persistance.Repositories
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly AppDbContext _context;

        public CurrencyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Currency>> GetAllActiveAsync(CancellationToken cancellationToken = default) =>
            await _context.Currencies
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CountryName)
                .ToListAsync(cancellationToken);

        public async Task<List<Currency>> GetByCountryCodeAsync(string countryCode, CancellationToken cancellationToken = default) =>
            await _context.Currencies
                .AsNoTracking()
                .Where(c => c.IsActive && c.CountryCode == countryCode.ToUpperInvariant())
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);

        public async Task<Currency?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) =>
            await _context.Currencies
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Code == code.ToUpperInvariant(), cancellationToken);
    }
}
