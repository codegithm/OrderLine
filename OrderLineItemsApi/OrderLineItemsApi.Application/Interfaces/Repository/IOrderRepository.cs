using OrderLineItemsApi.Domain.Entities;
using OrderLineItemsApi.Domain.Enums;

namespace OrderLineItemsApi.Application.Interfaces.Repository
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Order?> GetByIdWithLineItemsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(List<Order> Items, int TotalCount)> GetPagedAsync(
            Guid? customerId = null, 
            OrderStatusEnum? status = null, 
            int page = 1, 
            int pageSize = 20,
            string? sort = null,
            CancellationToken cancellationToken = default);
        Task AddAsync(Order order, CancellationToken cancellationToken = default);
        void Update(Order order);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
