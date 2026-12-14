using FluentValidation;
using MapsterMapper;
using Microsoft.Extensions.Logging;
using Atm.Application.Abstractions.Repositories;
using Atm.Application.Abstractions.Services;
using Atm.Application.DTOs;
using Atm.Application.Exceptions;
using Atm.Application.Utilities.Accounts;
using Atm.Application.Utilities.Validation;
using Atm.Domain.Entities;
using Atm.Domain.Interfaces;
using Atm.Domain.Business;

namespace Atm.Application.Services;

/// <summary>
/// Validates each request, applies the operation on the account aggregate and saves the new balance
/// and its transaction in one unit of work. The account list and history are read through the read repository.
/// </summary>
internal class AccountService(
    IAccountRepository accounts,
    ITransactionRepository transactions,
    IAtmReadRepository readRepository,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider timeProvider,
    IMapper mapper,
    IValidator<DepositRequestDto> depositValidator,
    IValidator<WithdrawRequestDto> withdrawValidator,
    IValidator<GetAccountsRequestDto> accountsValidator,
    IValidator<GetTransactionsRequestDto> transactionsValidator,
    ILogger<AccountService> logger) : IAccountService
{
    public async Task<PagedResultDto<AccountDto>> GetAccountsAsync(GetAccountsRequestDto request, CancellationToken cancellationToken)
    {
        await accountsValidator.ValidateOrThrowAsync(request, cancellationToken);

        return await readRepository.GetAccountsPageAsync(currentUser.Id, request.Page, request.PageSize, cancellationToken);
    }

    public async Task<TransactionDto> DepositAsync(DepositRequestDto request, CancellationToken cancellationToken)
    {
        await depositValidator.ValidateOrThrowAsync(request, cancellationToken);

        return await RecordAsync(
            request.AccountId,
            account => account.Deposit(Money.CreatePositive(request.Amount), timeProvider.GetUtcNow().UtcDateTime),
            cancellationToken);
    }

    public async Task<TransactionDto> WithdrawAsync(WithdrawRequestDto request, CancellationToken cancellationToken)
    {
        await withdrawValidator.ValidateOrThrowAsync(request, cancellationToken);

        return await RecordAsync(
            request.AccountId,
            account => account.Withdraw(Money.CreatePositive(request.Amount), timeProvider.GetUtcNow().UtcDateTime),
            cancellationToken);
    }

    public async Task<PagedResultDto<TransactionDto>> GetTransactionsAsync(GetTransactionsRequestDto request, CancellationToken cancellationToken)
    {
        await transactionsValidator.ValidateOrThrowAsync(request, cancellationToken);

        return await readRepository.GetTransactionsPageAsync(currentUser.Id, request.AccountId, request.Page, request.PageSize, cancellationToken)
            ?? throw new NotFoundException(nameof(Account), request.AccountId);
    }

    private async Task<TransactionDto> RecordAsync(Guid accountId, Func<Account, Transaction> operation, CancellationToken cancellationToken)
    {
        var account = await accounts.GetOwnedForUpdateAsync(accountId, currentUser, cancellationToken);

        var transaction = operation(account);
        transactions.Add(transaction);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "{TransactionType} {TransactionId} of {Amount} recorded on account {AccountId}",
            transaction.Type, transaction.Id, transaction.Amount.Amount, account.Id);

        return mapper.Map<TransactionDto>(transaction);
    }
}
