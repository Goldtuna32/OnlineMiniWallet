using FluentValidation;

namespace KpayMini.Domain.Features.WalletUser.ChangePinCode
{
    public class ChangePinCodeValidator : AbstractValidator<ChangePinRequestModel>
    {
        public ChangePinCodeValidator() 
        {
            RuleFor(x => x.newPin)
                .NotEmpty().WithMessage("pin code is required.")
                .Length(4).WithMessage("New pin code must be exactly 4 characters long.");
        }
         
    }
}
