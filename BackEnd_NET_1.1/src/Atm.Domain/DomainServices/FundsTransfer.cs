using Atm.Domain.Aggregates;
using Atm.Domain.Exceptions;
using Atm.Domain.ValueObjects;

namespace Atm.Domain.DomainServices;

/// <summary>
/// Transfer rule across two account aggregates. It validates both accounts and debits the source
/// before crediting the destination, so a failed transfer changes neither account.
/// </summary>
public static class FundsTransfer
{
    public static TransferReceipt Execute(Account source, Account destination, Money amount, DateTime occurredAt)
    {
        if (source.Id == destination.Id)
        {
            throw new InvalidTransferException("The source and destination accounts must be different.");
        }

        if (source.UserId != destination.UserId)
        {
            throw new InvalidTransferException("Transfers are only allowed between accounts of the same user.");
        }

        var transferId = Guid.CreateVersion7();
        var debit = source.TransferOut(amount, transferId, destination.Id, occurredAt);
        var credit = destination.TransferIn(amount, transferId, source.Id, occurredAt);

        return new TransferReceipt(transferId, debit, credit);
    }
}
