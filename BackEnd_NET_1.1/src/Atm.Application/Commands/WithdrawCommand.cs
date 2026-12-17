namespace Atm.Application.Commands;

/// <summary>
/// Withdraws an amount from one of the current user's accounts if the balance covers it.
/// </summary>
public record class WithdrawCommand(Guid AccountId, decimal Amount);
