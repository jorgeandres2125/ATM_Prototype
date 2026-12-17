using System.ComponentModel.DataAnnotations;
using Atm.Domain.Entities;
using Atm.Domain.Enums;
using Atm.Domain.Exceptions;
using Atm.Domain.Factories;
using Atm.Domain.ValueObjects;

namespace Atm.Domain.Aggregates;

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

    internal Account(Guid id, Guid userId, string number, string name, DateTime createdAt)
        : base(id, createdAt)
    {
        UserId = userId;
        Number = number;
        Name = name;
        Balance = Money.Zero;
    }

    public Transaction Deposit(Money amount, DateTime occurredAt)
    {
        Credit(amount);
        return TransactionFactory.Record(Id, TransactionTypeEnum.Deposit, amount, Balance, occurredAt);
    }

    public Transaction Withdraw(Money amount, DateTime occurredAt)
    {
        Debit(amount);
        return TransactionFactory.Record(Id, TransactionTypeEnum.Withdrawal, amount, Balance, occurredAt);
    }

    internal Transaction TransferOut(Money amount, Guid transferId, Guid destinationAccountId, DateTime occurredAt)
    {
        Debit(amount);
        return TransactionFactory.Record(Id, TransactionTypeEnum.TransferOut, amount, Balance, occurredAt, transferId, destinationAccountId);
    }

    internal Transaction TransferIn(Money amount, Guid transferId, Guid sourceAccountId, DateTime occurredAt)
    {
        Credit(amount);
        return TransactionFactory.Record(Id, TransactionTypeEnum.TransferIn, amount, Balance, occurredAt, transferId, sourceAccountId);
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
