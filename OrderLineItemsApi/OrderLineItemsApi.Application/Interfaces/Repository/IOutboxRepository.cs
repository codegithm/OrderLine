using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Application.Interfaces.Repository
{
    public interface IOutboxRepository
    {
        Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
