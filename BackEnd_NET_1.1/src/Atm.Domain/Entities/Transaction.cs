using Atm.Domain.Business;
using Atm.Domain.Enums;

namespace Atm.Domain.Entities;

/// <summary>
/// Immutable ledger entry for one balance change, holding the account balance right after it.
/// Only <see cref="Account"/> creates transactions, and no operation modifies or deletes them.
/// </summary>
public class Transaction : Entity
{
    public Guid AccountId { get; private set; }

    public TransactionTypeEnum Type { get; private set; }

    public Money Amount { get; private set; }

    public Money BalanceAfter { get; private set; }

    public Guid? TransferId { get; private set; }

    public Guid? CounterpartyAccountId { get; private set; }

    private Transaction()
    {
    }

    private Transaction(
        Guid id,
        Guid accountId,
        TransactionTypeEnum type,
        Money amount,
        Money balanceAfter,
        Guid? transferId,
        Guid? counterpartyAccountId,
        DateTime createdAt)
        : base(id, createdAt)
    {
        AccountId = accountId;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        TransferId = transferId;
        CounterpartyAccountId = counterpartyAccountId;
    }

    internal static Transaction Record(
        Guid accountId,
        TransactionTypeEnum type,
        Money amount,
        Money balanceAfter,
        DateTime occurredAt,
        Guid? transferId = null,
        Guid? counterpartyAccountId = null) =>
        new(NewId(), accountId, type, amount, balanceAfter, transferId, counterpartyAccountId, occurredAt);
}
