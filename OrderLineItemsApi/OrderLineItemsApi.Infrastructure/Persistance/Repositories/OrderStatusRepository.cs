using Microsoft.EntityFrameworkCore;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Infrastructure.Persistance.Repositories
{
    public class OrderStatusRepository : IOrderStatusRepository
    {
        private readonly AppDbContext _context;

        public OrderStatusRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderStatus>> GetAllActiveAsync(CancellationToken cancellationToken = default) =>
            await _context.OrderStatuses
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync(cancellationToken);

        public async Task<OrderStatus?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            await _context.OrderStatuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        public async Task<OrderStatus?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
            await _context.OrderStatuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Name == name, cancellationToken);
    }
}
