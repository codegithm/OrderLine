using OrderLineItemsApp.Domain.Events;

namespace OrderLineItemsApp.Application.Interfaces
{
    public interface IOrderProcessor
    {
        Task ProcessOrderCreatedAsync(OrderCreatedEvent orderEvent, CancellationToken cancellationToken = default);
    }
}
