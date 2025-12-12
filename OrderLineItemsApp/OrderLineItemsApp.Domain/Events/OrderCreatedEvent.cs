namespace OrderLineItemsApp.Domain.Events
{
    /// <summary>
    /// Event published when an order is created in the API
    /// </summary>
    public class OrderCreatedEvent
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string CorrelationId { get; set; } = string.Empty;
        public List<OrderLineItemDto> LineItems { get; set; } = new();
    }

    public class OrderLineItemDto
    {
        public string ProductSku { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
