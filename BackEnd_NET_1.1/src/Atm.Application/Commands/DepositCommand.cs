namespace Atm.Application.Commands;

/// <summary>
/// Deposits an amount into one of the current user's accounts.
/// </summary>
public record class DepositCommand(Guid AccountId, decimal Amount);
