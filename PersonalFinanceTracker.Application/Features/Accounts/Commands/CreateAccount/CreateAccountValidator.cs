using FluentValidation;

namespace PersonalFinanceTracker.Application.Features.Accounts.Commands.CreateAccount
{
    public class CreateAccountValidator : AbstractValidator<CreateAccountCommand>
    {
        public CreateAccountValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Account name is required.")
                .MaximumLength(100).WithMessage("Account name must not exceed 100 characters.");

            RuleFor(x => x.Currency)
                .IsInEnum().WithMessage("Invalid currency.");

            RuleFor(x => x.InitialBalance)
                .GreaterThanOrEqualTo(0).WithMessage("Initial balance must be greater than or equal to 0.");
        }
    }
}
