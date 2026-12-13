namespace Atm.Application.DTOs;

/// <summary>
/// Deposits an amount into one of the current user's accounts.
/// </summary>
public record class DepositRequestDto(Guid AccountId, decimal Amount);
