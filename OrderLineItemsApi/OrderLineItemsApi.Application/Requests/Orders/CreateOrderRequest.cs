using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.Requests.Orders
{
    public class CreateOrderRequest
    {
        public Guid CustomerId { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public List<OrderLineItemDto> LineItems { get; set; } = new();
    }
}
