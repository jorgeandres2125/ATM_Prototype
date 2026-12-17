using FluentValidation;
using Atm.Application.Commands;
using Atm.Application.DTOs;
using Atm.Application.Validators;
using Atm.Domain.DomainServices;
using Atm.Domain.RepositoryInterfaces;
using Atm.Domain.ValueObjects;

namespace Atm.Application.UseCases;

/// <summary>
/// Deposits an amount into one of the current user's accounts and records the transaction.
/// </summary>
internal class DepositUseCase(
    IAccountRepository accounts,
    ICurrentUser currentUser,
    TimeProvider timeProvider,
    IValidator<DepositCommand> validator,
    AccountTransactionRecorder recorder)
{
    public async Task<TransactionDto> ExecuteAsync(DepositCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateOrThrowAsync(command, cancellationToken);

        var account = await accounts.GetOwnedForUpdateAsync(command.AccountId, currentUser, cancellationToken);
        var transaction = account.Deposit(Money.CreatePositive(command.Amount), timeProvider.GetUtcNow().UtcDateTime);

        return await recorder.SaveAsync(account, transaction, cancellationToken);
    }
}
