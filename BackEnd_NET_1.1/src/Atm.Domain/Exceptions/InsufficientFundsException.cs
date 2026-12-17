using Atm.Domain.ValueObjects;

namespace Atm.Domain.Exceptions;

/// <summary>
/// A debit asks for more money than the account balance holds.
/// </summary>
public class InsufficientFundsException(Money available, Money requested)
    : DomainException($"Insufficient funds. Available balance: {available}; requested amount: {requested}.");
