using FluentValidation;
using Atm.Application.Commands;
using Atm.Application.DTOs;
using Atm.Application.Validators;
using Atm.Domain.DomainServices;
using Atm.Domain.RepositoryInterfaces;
using Atm.Domain.ValueObjects;

namespace Atm.Application.UseCases;

/// <summary>
/// Withdraws an amount from one of the current user's accounts if the balance covers it, and records the transaction.
/// </summary>
internal class WithdrawUseCase(
    IAccountRepository accounts,
    ICurrentUser currentUser,
    TimeProvider timeProvider,
    IValidator<WithdrawCommand> validator,
    AccountTransactionRecorder recorder)
{
    public async Task<TransactionDto> ExecuteAsync(WithdrawCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateOrThrowAsync(command, cancellationToken);

        var account = await accounts.GetOwnedForUpdateAsync(command.AccountId, currentUser, cancellationToken);
        var transaction = account.Withdraw(Money.CreatePositive(command.Amount), timeProvider.GetUtcNow().UtcDateTime);

        return await recorder.SaveAsync(account, transaction, cancellationToken);
    }
}
