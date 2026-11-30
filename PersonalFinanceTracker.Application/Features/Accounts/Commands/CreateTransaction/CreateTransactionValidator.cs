using FluentValidation;
using PersonalFinanceTracker.Constants.Enums;

namespace PersonalFinanceTracker.Application.Features.Accounts.Commands.CreateTransaction
{
    public sealed class CreateTransactionValidator : AbstractValidator<CreateTransactionCommand>
    {
        public CreateTransactionValidator()
        {
            RuleFor(x => x.AccountId).GreaterThan(0).WithMessage("AccountId should have a value");
            RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount should be > 0");
            RuleFor(x => x.Type).IsInEnum().WithMessage("Type should be a valid TransactionType");
            RuleFor(x => x.Description).MaximumLength(500).WithMessage("Description should be less than 500 chars");
            When(x => x.Type is TransactionType.Income or TransactionType.Expense, () =>
            {
                RuleFor(x => x.CategoryId)
                .NotNull().GreaterThan(0).WithMessage("CategoryId is required for income and expense.");
            });

            When(x => x.Type == TransactionType.Transfer, () =>
            {
                RuleFor(x => x.TargetAccountId)
                .NotNull().GreaterThan(0).WithMessage("TargetAccountId is required for transfer.")
                .NotEqual(x => x.AccountId).WithMessage("Cannot transfer to the same account.");

            });
        }
    }
}
