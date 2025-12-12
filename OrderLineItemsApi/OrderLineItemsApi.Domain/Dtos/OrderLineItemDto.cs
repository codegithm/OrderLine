namespace OrderLineItemsApi.Domain.Dtos
{
    public class OrderLineItemDto
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public string ProductSku { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
