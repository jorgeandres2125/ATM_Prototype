using FluentValidation;
using MapsterMapper;
using Microsoft.Extensions.Logging;
using Atm.Application.Abstractions.Services;
using Atm.Application.DTOs;
using Atm.Application.Utilities.Accounts;
using Atm.Application.Utilities.Validation;
using Atm.Domain.Entities;
using Atm.Domain.Interfaces;
using Atm.Domain.Utilities;

namespace Atm.Application.Services;

/// <summary>
/// Transfers between two accounts of the current user and saves both balances and both transactions at once.
/// </summary>
internal class TransferService(
    IAccountRepository accounts,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider timeProvider,
    IMapper mapper,
    IValidator<TransferRequestDto> validator,
    ILogger<TransferService> logger) : ITransferService
{
    public async Task<TransferDto> TransferAsync(TransferRequestDto request, CancellationToken cancellationToken)
    {
        await validator.ValidateOrThrowAsync(request, cancellationToken);

        var source = await accounts.GetOwnedForUpdateAsync(request.SourceAccountId, currentUser, cancellationToken);
        var destination = await accounts.GetOwnedForUpdateAsync(request.DestinationAccountId, currentUser, cancellationToken);

        var receipt = FundsTransfer.Execute(source, destination, Money.CreatePositive(request.Amount), timeProvider.GetUtcNow().UtcDateTime);
        transactions.Add(receipt.Debit);
        transactions.Add(receipt.Credit);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Transfer {TransferId} of {Amount} from account {SourceAccountId} ({DebitTransactionId}) to account {DestinationAccountId} ({CreditTransactionId})",
            receipt.TransferId, receipt.Debit.Amount.Amount, source.Id, receipt.Debit.Id, destination.Id, receipt.Credit.Id);

        return mapper.Map<TransferDto>(receipt);
    }
}
