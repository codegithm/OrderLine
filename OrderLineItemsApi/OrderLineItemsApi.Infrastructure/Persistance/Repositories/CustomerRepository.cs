using Microsoft.EntityFrameworkCore;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Infrastructure.Persistance.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        public async Task<(List<Customer> Items, int TotalCount)> GetPagedAsync(
            string? search = null,
            int page = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(c => c.Name.Contains(s) || c.Email.Contains(s));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<string?> GetCountryCodeAsync(Guid customerId, CancellationToken cancellationToken = default) =>
            await _context.Customers
                .AsNoTracking()
                .Where(c => c.Id == customerId)
                .Select(c => c.CountryCode)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default) =>
            await _context.Customers.AddAsync(customer, cancellationToken);

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
            await _context.SaveChangesAsync(cancellationToken);
    }
}
