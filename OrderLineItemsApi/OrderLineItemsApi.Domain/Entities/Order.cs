using OrderLineItemsApi.Domain.Enums;

namespace OrderLineItemsApi.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public OrderStatusEnum Status { get; set; } = OrderStatusEnum.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public string CurrencyCode { get; set; } = "ZAR";
        public List<OrderLineItem> LineItems { get; set; } = new();

        // Concurrency token
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }

}
