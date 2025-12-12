using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Application.Requests.Orders
{
    public class AddLineItemsRequest
    {
        public Guid OrderId { get; set; }
        public List<OrderLineItemDto> LineItems { get; set; } = new();
    }
}
