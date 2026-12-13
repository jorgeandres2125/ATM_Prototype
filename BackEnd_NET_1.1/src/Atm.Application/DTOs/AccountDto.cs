namespace Atm.Application.DTOs;

/// <summary>
/// Account with its current balance.
/// </summary>
public record class AccountDto(Guid Id, string Number, string Name, decimal Balance);
