using FluentValidation;

namespace PersonalFinanceTracker.Application.Features.Categories.Commands.CreateCategory
{
    public sealed class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(100).WithMessage("Name should be less then 100 chars");

            RuleFor(x => x.Type)
                .IsInEnum()
                .NotEqual(Constants.Enums.TransactionType.Transfer).WithMessage("Type cannot be Transfer");
        }
    }
}
