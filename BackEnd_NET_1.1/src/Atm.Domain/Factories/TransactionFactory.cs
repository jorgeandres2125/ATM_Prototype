using Atm.Domain.Entities;
using Atm.Domain.Enums;
using Atm.Domain.ValueObjects;

namespace Atm.Domain.Factories;

/// <summary>
/// Records a ledger entry with a version 7 GUID. It is internal so that only the account aggregate can create
/// transactions, always with the balance that results from the change.
/// </summary>
internal static class TransactionFactory
{
    public static Transaction Record(
        Guid accountId,
        TransactionTypeEnum type,
        Money amount,
        Money balanceAfter,
        DateTime occurredAt,
        Guid? transferId = null,
        Guid? counterpartyAccountId = null) =>
        new(Guid.CreateVersion7(), accountId, type, amount, balanceAfter, transferId, counterpartyAccountId, occurredAt);
}
