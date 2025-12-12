namespace OrderLineItemsApi.Application.Requests.Orders
{
    public class GetOrdersRequest
    {
        public Guid? CustomerId { get; set; }
        public string? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? Sort { get; set; }
    }
}
