using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Application.Interfaces.Repository
{
    public interface IOrderStatusRepository
    {
        Task<List<OrderStatus>> GetAllActiveAsync(CancellationToken cancellationToken = default);
        Task<OrderStatus?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<OrderStatus?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}
