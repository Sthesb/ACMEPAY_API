using ACMEPAY.API.Dtos;
using FluentValidation;

namespace ACMEPAY.API.Validators
{
    public class AuthorizePaymentRequestValidator : AbstractValidator<AuthorizePaymentRequest>
    {
        public AuthorizePaymentRequestValidator()
        {
            RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than 0");
            RuleFor(x => x.Currency).NotEmpty().Length(3).WithMessage("Currency must be a 3-letter code");
            RuleFor(x => x.CardNumber).NotEmpty().Length(13,19).WithMessage("Card number must be between 13 and 19 digits");
            RuleFor(x => x.CardHolderName).NotEmpty().MinimumLength(2);
            RuleFor(x => x.ExpirationMonth).InclusiveBetween(1,12);
            RuleFor(x => x.ExpirationYear).GreaterThanOrEqualTo(DateTime.UtcNow.Year);
            RuleFor(x => x.Cvv).Matches("^[0-9]{3,4}$").WithMessage("CVV must be 3 or 4 digits");
            RuleFor(x => x.OrderReference).NotEmpty().MaximumLength(50);
        }
    }
}
