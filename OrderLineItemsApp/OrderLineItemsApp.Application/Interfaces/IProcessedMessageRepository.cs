namespace OrderLineItemsApp.Application.Interfaces
{
    public interface IProcessedMessageRepository
    {
        Task<bool> IsMessageProcessedAsync(string messageId, CancellationToken cancellationToken = default);
        Task MarkMessageAsProcessedAsync(string messageId, string messageType, Guid orderId, string? correlationId = null, CancellationToken cancellationToken = default);
    }
}
