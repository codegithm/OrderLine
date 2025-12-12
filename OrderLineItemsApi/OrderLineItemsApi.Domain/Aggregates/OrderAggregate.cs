using OrderLineItemsApi.Domain.Entities;
using OrderLineItemsApi.Domain.Enums;

namespace OrderLineItemsApi.Domain.Aggregates
{
    public class OrderAggregate
    {
        private readonly List<OrderLineItem> _lineItems = new();

        public Guid Id { get; private set; }
        public Guid CustomerId { get; private set; }
        public OrderStatusEnum Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string CurrencyCode { get; private set; } = "ZAR";
        public decimal TotalAmount { get; private set; }

        public IReadOnlyCollection<OrderLineItem> LineItems => _lineItems.AsReadOnly();
        private OrderAggregate() { } // EF Core constructor

        public OrderAggregate(Guid customerId, string currencyCode)
        {
            Id = Guid.NewGuid();
            CustomerId = customerId;
            CurrencyCode = currencyCode;
            CreatedAt = DateTime.UtcNow;
            Status = OrderStatusEnum.Pending;
        }

        public void AddLineItem(string productSku, int quantity, decimal unitPrice)
        {
            if (quantity <= 0)
                throw new InvalidOperationException("Quantity must be greater than zero.");

            if (unitPrice < 0)
                throw new InvalidOperationException("Unit price cannot be negative.");

            var item = new OrderLineItem
            {
                Id = Guid.NewGuid(),
                OrderId = Id,
                ProductSku = productSku,
                Quantity = quantity,
                UnitPrice = unitPrice
            };

            _lineItems.Add(item);
            RecalculateTotal();
        }

        public void RemoveLineItem(Guid lineItemId)
        {
            var item = _lineItems.FirstOrDefault(li => li.Id == lineItemId);
            if (item == null)
                throw new InvalidOperationException("Line item not found.");

            _lineItems.Remove(item);
            RecalculateTotal();
        }

        public void ChangeStatus(OrderStatusEnum newStatus)
        {
            if (Status == OrderStatusEnum.Completed || Status == OrderStatusEnum.Cancelled)
                throw new InvalidOperationException("Cannot change status of a completed or cancelled order.");

            Status = newStatus;
        }

        private void RecalculateTotal()
        {
            TotalAmount = _lineItems.Sum(li => li.Quantity * li.UnitPrice);
        }
    }
}