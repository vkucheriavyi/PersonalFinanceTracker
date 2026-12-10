using MediatR;
using PersonalFinanceTracker.Constants.Enums;

namespace PersonalFinanceTracker.Application.Features.Categories.CreateCategory
{
    public sealed record CreateCategoryCommand(string Name, TransactionType Type) : IRequest<int>;
}
