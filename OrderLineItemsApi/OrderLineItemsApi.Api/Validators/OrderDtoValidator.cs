using FluentValidation;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Api.Validators
{
    public class OrderDtoValidator : AbstractValidator<OrderDto>
    {
        public OrderDtoValidator()
        {
            RuleFor(x => x.CustomerId).NotEmpty();
            RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
            RuleFor(x => x.LineItems).NotEmpty();
            RuleForEach(x => x.LineItems).SetValidator(new OrderLineItemDtoValidator());
        }
    }

    public class OrderLineItemDtoValidator : AbstractValidator<OrderLineItemDto>
    {
        public OrderLineItemDtoValidator()
        {
            RuleFor(x => x.ProductSku).NotEmpty();
            RuleFor(x => x.Quantity).GreaterThan(0);
            RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0);
        }
    }
}
