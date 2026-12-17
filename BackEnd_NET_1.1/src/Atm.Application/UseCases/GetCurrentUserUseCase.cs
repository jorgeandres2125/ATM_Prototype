using Atm.Application.Abstractions.Repositories;
using Atm.Application.DTOs;
using Atm.Application.Exceptions;
using Atm.Domain.DomainServices;

namespace Atm.Application.UseCases;

/// <summary>
/// Reads the current user with their accounts and balances.
/// </summary>
internal class GetCurrentUserUseCase(IAtmReadRepository readRepository, ICurrentUser currentUser)
{
    public async Task<UserDto> ExecuteAsync(CancellationToken cancellationToken) =>
        await readRepository.GetUserWithAccountsAsync(currentUser.Id, cancellationToken)
        ?? throw new NotFoundException("User", currentUser.Id);
}
