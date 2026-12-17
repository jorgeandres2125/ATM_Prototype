using FluentValidation;
using MapsterMapper;
using Microsoft.Extensions.Logging;
using Atm.Application.Commands;
using Atm.Application.DTOs;
using Atm.Application.Validators;
using Atm.Domain.DomainServices;
using Atm.Domain.RepositoryInterfaces;
using Atm.Domain.ValueObjects;

namespace Atm.Application.UseCases;

/// <summary>
/// Transfers an amount between two accounts of the current user and saves both balances and both transactions at once.
/// </summary>
internal class TransferUseCase(
    IAccountRepository accounts,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider timeProvider,
    IMapper mapper,
    IValidator<TransferCommand> validator,
    ILogger<TransferUseCase> logger)
{
    public async Task<TransferDto> ExecuteAsync(TransferCommand command, CancellationToken cancellationToken)
    {
        await validator.ValidateOrThrowAsync(command, cancellationToken);

        var source = await accounts.GetOwnedForUpdateAsync(command.SourceAccountId, currentUser, cancellationToken);
        var destination = await accounts.GetOwnedForUpdateAsync(command.DestinationAccountId, currentUser, cancellationToken);

        var receipt = FundsTransfer.Execute(source, destination, Money.CreatePositive(command.Amount), timeProvider.GetUtcNow().UtcDateTime);
        transactions.Add(receipt.Debit);
        transactions.Add(receipt.Credit);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Transfer {TransferId} of {Amount} from account {SourceAccountId} ({DebitTransactionId}) to account {DestinationAccountId} ({CreditTransactionId})",
            receipt.TransferId, receipt.Debit.Amount.Amount, source.Id, receipt.Debit.Id, destination.Id, receipt.Credit.Id);

        return mapper.Map<TransferDto>(receipt);
    }
}
