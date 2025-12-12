using Microsoft.EntityFrameworkCore;
using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Domain.Entities;
using OrderLineItemsApi.Domain.Enums;

namespace OrderLineItemsApi.Infrastructure.Persistance.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await _context.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        public async Task<Order?> GetByIdWithLineItemsAsync(Guid id, CancellationToken cancellationToken = default) =>
            await _context.Orders
                .Include(o => o.LineItems)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        public async Task<(List<Order> Items, int TotalCount)> GetPagedAsync(
            Guid? customerId = null,
            OrderStatusEnum? status = null,
            int page = 1,
            int pageSize = 20,
            string? sort = null,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.LineItems)
                .AsQueryable();

            // Filter by customerId
            if (customerId.HasValue && customerId.Value != Guid.Empty)
            {
                query = query.Where(o => o.CustomerId == customerId.Value);
            }

            // Filter by status
            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            // Sorting
            query = sort switch
            {
                "createdAt" => query.OrderBy(o => o.CreatedAt),
                "-createdAt" => query.OrderByDescending(o => o.CreatedAt),
                "totalAmount" => query.OrderBy(o => o.TotalAmount),
                "-totalAmount" => query.OrderByDescending(o => o.TotalAmount),
                _ => query.OrderByDescending(o => o.CreatedAt)
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task AddAsync(Order order, CancellationToken cancellationToken = default) =>
            await _context.Orders.AddAsync(order, cancellationToken);

        public void Update(Order order) =>
            _context.Orders.Update(order);

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
            await _context.SaveChangesAsync(cancellationToken);
    }
}
