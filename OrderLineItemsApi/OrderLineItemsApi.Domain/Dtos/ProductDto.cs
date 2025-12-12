namespace OrderLineItemsApi.Domain.Dtos
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal UnitPrice { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
    }
}
