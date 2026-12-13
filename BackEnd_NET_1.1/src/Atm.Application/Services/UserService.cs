using Atm.Application.Abstractions.Repositories;
using Atm.Application.Abstractions.Services;
using Atm.Application.DTOs;
using Atm.Application.Exceptions;
using Atm.Domain.Interfaces;

namespace Atm.Application.Services;

/// <summary>
/// Reads the current user with their accounts and balances.
/// </summary>
internal class UserService(IAtmReadRepository readRepository, ICurrentUser currentUser) : IUserService
{
    public async Task<UserDto> GetCurrentAsync(CancellationToken cancellationToken) =>
        await readRepository.GetUserWithAccountsAsync(currentUser.Id, cancellationToken)
        ?? throw new NotFoundException("User", currentUser.Id);
}
