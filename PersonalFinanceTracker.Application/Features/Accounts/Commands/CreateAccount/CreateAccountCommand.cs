using MediatR;
using PersonalFinanceTracker.Constants.Enums;

namespace PersonalFinanceTracker.Application.Features.Accounts.Commands.CreateAccount
{
    public record CreateAccountCommand(string Name, Currency Currency, decimal InitialBalance) : IRequest<int>;
}
