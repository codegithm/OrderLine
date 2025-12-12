namespace OrderLineItemsApp.Application.Interfaces
{
    public interface IOrderApiClient
    {
        Task UpdateOrderStatusAsync(Guid orderId, string status, string correlationId, CancellationToken cancellationToken = default);
    }
}
