using MediatR;
using PersonalFinanceTracker.Constants.Enums;

namespace PersonalFinanceTracker.Application.Features.Accounts.Commands.CreateTransaction
{
    public sealed record CreateTransactionCommand(
        int AccountId,
        int? TargetAccountId,
        int? CategoryId,
        TransactionType Type,
        decimal Amount,
        decimal? ExchangeRate,
        string? Description,
        DateTime? DateUtc) : IRequest<int>;
}
