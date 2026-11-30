using MediatR;
using PersonalFinanceTracker.Abstractions.Repositories;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Domain.Exceptions;

namespace PersonalFinanceTracker.Application.Features.Accounts.Commands.CreateTransaction
{
    public sealed class CreateTransactionHandler : IRequestHandler<CreateTransactionCommand, int>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateTransactionHandler(ITransactionRepository transactionRepository, ICategoryRepository categoryRepository, IAccountRepository accountRepository, IUnitOfWork unitOfWork)
        {
            _transactionRepository = transactionRepository;
            _categoryRepository = categoryRepository;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(request.AccountId, cancellationToken);

            if (account == null) throw new DomainException($"Account with ID {request.AccountId} not found.");

            Transaction transaction;

            switch (request.Type)
            {
                case Constants.Enums.TransactionType.Income:
                    {
                        var category = request.CategoryId.HasValue ? await _categoryRepository.GetByIdAsync(request.CategoryId.Value, cancellationToken) : null;

                        if (category == null)
                            throw new DomainException($"Category with ID {request.CategoryId} not found for income transaction.");
                        if (category.Type != request.Type)
                            throw new DomainException($"Category with ID {request.CategoryId} is not of type Income.");

                        account.Deposit(request.Amount);
                        transaction = Transaction.CreateIncome(account, category, request.Amount, request.Description, request.DateUtc);
                        break;
                    }

                case Constants.Enums.TransactionType.Expense:
                    {
                        var category = request.CategoryId.HasValue ? await _categoryRepository.GetByIdAsync(request.CategoryId.Value, cancellationToken) : null;

                        if (category == null)
                            throw new DomainException($"Category with ID {request.CategoryId} not found for expense transaction.");
                        if (category.Type != request.Type)
                            throw new DomainException($"Category with ID {request.CategoryId} is not of type Expense.");

                        account.Withdraw(request.Amount);
                        transaction = Transaction.CreateExpense(account, category, request.Amount, request.Description, request.DateUtc);
                        break;
                    }


                case Constants.Enums.TransactionType.Transfer:
                    {

                        var targetAccount = request.TargetAccountId.HasValue ? await _accountRepository.GetByIdAsync(request.TargetAccountId.Value, cancellationToken) : null;

                        if (targetAccount == null)
                            throw new DomainException($"Target account with ID {request.TargetAccountId} not found for transfer transaction.");

                        var creditedAmount = account.Currency == targetAccount.Currency
                            ? request.Amount
                            : request.Amount * (request.ExchangeRate ?? throw new DomainException("Exchange rate is required for cross-currency transfer."));

                        account.Withdraw(request.Amount);
                        targetAccount.Deposit(creditedAmount);

                        transaction = Transaction.CreateTransfer(account, targetAccount!, request.Amount, request.DateUtc, request.ExchangeRate, request.Description);
                        break;
                    }

                default:
                    throw new DomainException($"Invalid transaction type: {request.Type}");

            }

            await _transactionRepository.AddAsync(transaction, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return transaction.Id;
        }
    }
}
