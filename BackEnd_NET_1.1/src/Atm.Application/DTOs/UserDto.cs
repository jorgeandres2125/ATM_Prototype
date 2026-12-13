namespace Atm.Application.DTOs;

/// <summary>
/// Current user with their accounts ordered by number and the sum of their balances.
/// </summary>
public record class UserDto(Guid Id, string Name, string Email, IReadOnlyList<AccountDto> Accounts)
{
    public decimal TotalBalance => Accounts.Sum(account => account.Balance);
}
