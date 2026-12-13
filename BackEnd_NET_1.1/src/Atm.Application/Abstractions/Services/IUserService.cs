using Atm.Application.DTOs;

namespace Atm.Application.Abstractions.Services;

/// <summary>
/// The current user with their accounts and balances.
/// </summary>
public interface IUserService
{
    Task<UserDto> GetCurrentAsync(CancellationToken cancellationToken);
}
