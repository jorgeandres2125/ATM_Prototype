using System.Globalization;
using Atm.Domain.Exceptions;

namespace Atm.Domain.ValueObjects;

/// <summary>
/// Non-negative amount of money in the single supported currency, with at most two decimal places.
/// Amounts with more decimals are rejected, never rounded.
/// </summary>
public readonly record struct Money
{
    public const int MaxDecimals = 2;
    public const decimal MaxAmount = 9_999_999_999_999_999.99m;

    public static readonly Money Zero = new(0m);

    public decimal Amount { get; }

    private Money(decimal amount) => Amount = amount;

    public static Money Create(decimal amount)
    {
        if (amount < 0)
        {
            throw new DomainValidationException(nameof(Amount), "The amount cannot be negative.");
        }

        return FromValidated(amount);
    }

    public static Money CreatePositive(decimal amount)
    {
        if (amount <= 0)
        {
            throw new DomainValidationException(nameof(Amount), "The amount must be greater than zero.");
        }

        return FromValidated(amount);
    }

    public static bool HasValidPrecision(decimal amount) => decimal.Round(amount, MaxDecimals) == amount;

    public bool IsZero => Amount == 0m;

    public bool IsGreaterThan(Money other) => Amount > other.Amount;

    public Money Add(Money other) => Create(Amount + other.Amount);

    public Money Subtract(Money other) => Create(Amount - other.Amount);

    public override string ToString() => Amount.ToString("0.00", CultureInfo.InvariantCulture);

    private static Money FromValidated(decimal amount)
    {
        if (!HasValidPrecision(amount))
        {
            throw new DomainValidationException(nameof(Amount), $"The amount cannot have more than {MaxDecimals} decimal places.");
        }

        if (amount > MaxAmount)
        {
            throw new DomainValidationException(nameof(Amount), $"The amount cannot exceed {MaxAmount.ToString(CultureInfo.InvariantCulture)}.");
        }

        return new Money(amount);
    }
}
