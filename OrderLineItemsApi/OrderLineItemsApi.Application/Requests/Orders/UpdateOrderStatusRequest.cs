namespace OrderLineItemsApi.Application.Requests.Orders
{
    public class UpdateOrderStatusRequest
    {
        public Guid OrderId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
