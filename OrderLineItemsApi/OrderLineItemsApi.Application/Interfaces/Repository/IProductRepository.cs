using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Application.Interfaces.Repository
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllActiveAsync(CancellationToken cancellationToken = default);
        Task<(List<Product> Items, int TotalCount)> GetPagedAsync(
            string? search = null,
            int page = 1,
            int pageSize = 50,
            CancellationToken cancellationToken = default);
        Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);
    }
}
