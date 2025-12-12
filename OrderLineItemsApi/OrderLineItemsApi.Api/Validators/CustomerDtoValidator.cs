using FluentValidation;
using OrderLineItemsApi.Application.Shared;
using OrderLineItemsApi.Domain.Dtos;

namespace OrderLineItemsApi.Api.Validators
{
    public class CustomerDtoValidator : AbstractValidator<CustomerDto>
    {
        public CustomerDtoValidator(ISadcCurrencyValidator sadc)
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(x => x.CountryCode)
                .NotEmpty()
                .Must(cc => !string.IsNullOrWhiteSpace(cc))
                .WithMessage("CountryCode is required")
                .Must(cc => sadc.GetAllowedPairs().ContainsKey(cc.ToUpperInvariant()))
                .WithMessage("CountryCode must be a valid SADC ISO alpha-2 code");
        }
    }
}
