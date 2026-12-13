using System.ComponentModel.DataAnnotations;
using Atm.Domain.Enums;
using Atm.Domain.Exceptions;
using Atm.Domain.Utilities;

namespace Atm.Domain.Entities;

/// <summary>
/// Aggregate root that owns the balance. Every balance change returns the immutable transaction
/// that records it, with the resulting balance; the balance never becomes negative.
/// </summary>
public class Account : Entity
{
    public const int NumberMaxLength = 20;
    public const int NameMaxLength = 100;

    public Guid UserId { get; private set; }

    [MaxLength(NumberMaxLength)]
    public string Number { get; private set; } = null!;

    [MaxLength(NameMaxLength)]
    public string Name { get; private set; } = null!;

    public Money Balance { get; private set; }

    private Account()
    {
    }

    private Account(Guid id, Guid userId, string number, string name, DateTime createdAt)
        : base(id, createdAt)
    {
        UserId = userId;
        Number = number;
        Name = name;
        Balance = Money.Zero;
    }

    public static Account Open(Guid userId, string number, string name, DateTime createdAt) =>
        new(
            NewId(),
            Guard.RequiredId(userId, nameof(UserId)),
            Guard.RequiredText(number, nameof(Number), NumberMaxLength),
            Guard.RequiredText(name, nameof(Name), NameMaxLength),
            createdAt);

    public Transaction Deposit(Money amount, DateTime occurredAt)
    {
        Credit(amount);
        return Transaction.Record(Id, TransactionTypeEnum.Deposit, amount, Balance, occurredAt);
    }

    public Transaction Withdraw(Money amount, DateTime occurredAt)
    {
        Debit(amount);
        return Transaction.Record(Id, TransactionTypeEnum.Withdrawal, amount, Balance, occurredAt);
    }

    internal Transaction TransferOut(Money amount, Guid transferId, Guid destinationAccountId, DateTime occurredAt)
    {
        Debit(amount);
        return Transaction.Record(Id, TransactionTypeEnum.TransferOut, amount, Balance, occurredAt, transferId, destinationAccountId);
    }

    internal Transaction TransferIn(Money amount, Guid transferId, Guid sourceAccountId, DateTime occurredAt)
    {
        Credit(amount);
        return Transaction.Record(Id, TransactionTypeEnum.TransferIn, amount, Balance, occurredAt, transferId, sourceAccountId);
    }

    private void Credit(Money amount)
    {
        EnsurePositive(amount);
        Balance = Balance.Add(amount);
    }

    private void Debit(Money amount)
    {
        EnsurePositive(amount);

        if (amount.IsGreaterThan(Balance))
        {
            throw new InsufficientFundsException(Balance, amount);
        }

        Balance = Balance.Subtract(amount);
    }

    private static void EnsurePositive(Money amount)
    {
        if (amount.IsZero)
        {
            throw new DomainValidationException(nameof(Money.Amount), "The amount must be greater than zero.");
        }
    }
}
