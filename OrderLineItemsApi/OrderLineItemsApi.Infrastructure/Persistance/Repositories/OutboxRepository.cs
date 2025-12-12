using OrderLineItemsApi.Application.Interfaces.Repository;
using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Infrastructure.Persistance.Repositories
{
    public class OutboxRepository : IOutboxRepository
    {
        private readonly AppDbContext _context;

        public OutboxRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default) =>
            await _context.OutboxMessages.AddAsync(message, cancellationToken);

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
            await _context.SaveChangesAsync(cancellationToken);
    }
}
