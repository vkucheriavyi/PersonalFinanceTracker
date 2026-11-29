using MediatR;
using PersonalFinanceTracker.Abstractions.Repositories;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Features.Accounts.Commands.CreateAccount
{
    public class CreateAccountHandler : IRequestHandler<CreateAccountCommand, int>
    {
        readonly IAccountRepository _accountRepository;
        readonly IUnitOfWork _unitOfWork;

        public CreateAccountHandler(IAccountRepository accountRepository, IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<int> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            var newAccount = new Account(
                initialBalance: request.InitialBalance,
                name: request.Name,
                currency: request.Currency);

            await _accountRepository.AddAsync(newAccount, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return newAccount.Id;
        }
    }
}
