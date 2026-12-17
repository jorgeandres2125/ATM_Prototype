using Atm.Domain.Enums;
using Atm.Domain.Factories;
using Atm.Domain.ValueObjects;

namespace Atm.Domain.Entities;

/// <summary>
/// Immutable ledger entry for one balance change, holding the account balance right after it.
/// Only the account aggregate creates transactions, through <see cref="TransactionFactory"/>, and no operation modifies or deletes them.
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

    internal Transaction(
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
}
