using OrderLineItemsApi.Domain.Entities;

namespace OrderLineItemsApi.Application.Interfaces.Repository
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(List<Customer> Items, int TotalCount)> GetPagedAsync(
            string? search = null,
            int page = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default);
        Task<string?> GetCountryCodeAsync(Guid customerId, CancellationToken cancellationToken = default);
        Task AddAsync(Customer customer, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
