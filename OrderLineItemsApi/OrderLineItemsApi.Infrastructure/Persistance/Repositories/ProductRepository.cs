using Microsoft.EntityFrameworkCore;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Infrastructure.Persistance.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllActiveAsync(CancellationToken cancellationToken = default) =>
            await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);

        public async Task<(List<Product> Items, int TotalCount)> GetPagedAsync(
            string? search = null,
            int page = 1,
            int pageSize = 50,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive);

            // Search by SKU or Name
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(p =>
                    p.Sku.ToLower().Contains(s) ||
                    p.Name.ToLower().Contains(s));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(p => p.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default) =>
            await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Sku == sku, cancellationToken);
    }
}
