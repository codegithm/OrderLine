using Microsoft.Extensions.Logging;
using OrderLineItemsApp.Application.Interfaces;
using OrderLineItemsApp.Domain.Events;

namespace OrderLineItemsApp.Application.Services
{
    public class OrderProcessor : IOrderProcessor
    {
        private readonly ILogger<OrderProcessor> _logger;
        private readonly IOrderApiClient _orderApiClient;

        public OrderProcessor(
            ILogger<OrderProcessor> logger,
            IOrderApiClient orderApiClient)
        {
            _logger = logger;
            _orderApiClient = orderApiClient;
        }

        public async Task ProcessOrderCreatedAsync(OrderCreatedEvent orderEvent, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "Processing OrderCreated event. OrderId: {OrderId}, CustomerId: {CustomerId}, TotalAmount: {TotalAmount} {Currency}, CorrelationId: {CorrelationId}",
                orderEvent.OrderId,
                orderEvent.CustomerId,
                orderEvent.TotalAmount,
                orderEvent.CurrencyCode,
                orderEvent.CorrelationId);

            try
            {
                // Simulate business processing - allocation, inventory check, etc.
                await SimulateAllocationProcessAsync(orderEvent, cancellationToken);

                // Update order status to Completed via API
                await _orderApiClient.UpdateOrderStatusAsync(
                    orderEvent.OrderId, 
                    "Completed", 
                    orderEvent.CorrelationId,
                    cancellationToken);

                _logger.LogInformation(
                    "Successfully processed order. OrderId: {OrderId}, Status: Completed, CorrelationId: {CorrelationId}",
                    orderEvent.OrderId,
                    orderEvent.CorrelationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to process order. OrderId: {OrderId}, CorrelationId: {CorrelationId}",
                    orderEvent.OrderId,
                    orderEvent.CorrelationId);
                throw;
            }
        }

        private async Task SimulateAllocationProcessAsync(OrderCreatedEvent orderEvent, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Simulating allocation process for order {OrderId} with {ItemCount} line items",
                orderEvent.OrderId,
                orderEvent.LineItems.Count);

            // Simulate some processing time (allocation, inventory check, etc.)
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

            foreach (var lineItem in orderEvent.LineItems)
            {
                _logger.LogDebug(
                    "Allocated inventory for Product: {ProductSku}, Quantity: {Quantity}",
                    lineItem.ProductSku,
                    lineItem.Quantity);
            }
        }
    }
}
