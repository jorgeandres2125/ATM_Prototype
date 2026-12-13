namespace Atm.Application.DTOs;

/// <summary>
/// Withdraws an amount from one of the current user's accounts if the balance covers it.
/// </summary>
public record class WithdrawRequestDto(Guid AccountId, decimal Amount);
