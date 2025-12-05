using FluentValidation;

namespace KpayMini.Domain.Features.WalletUser.CreateWalletUser
{
    public class UserRequestValidator : AbstractValidator<UserRequestModel>
    {
            public UserRequestValidator()
            {
                RuleFor(x => x.userName)
                    .NotEmpty().WithMessage("User name is required.")
                    .MaximumLength(100).WithMessage("User name cannot exceed 100 characters.");

                RuleFor(x => x.phoneNo)
                    .NotEmpty().WithMessage("Phone number is required.")
                    .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Phone number is not valid.");

                RuleFor(x => x.pinCode)
                    .NotEmpty().WithMessage("Pin code is required.")
                    .Length(4).WithMessage("Pin code must be exactly 4 characters long.");

                RuleFor(x => x.balance)
                    .GreaterThanOrEqualTo(0).When(x => x.balance.HasValue).WithMessage("Balance cannot be negative.");

            }
        }
    }
}
