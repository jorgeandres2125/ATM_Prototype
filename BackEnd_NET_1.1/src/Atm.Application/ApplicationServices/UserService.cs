using Atm.Application.Abstractions.Services;
using Atm.Application.DTOs;
using Atm.Application.UseCases;

namespace Atm.Application.ApplicationServices;

/// <summary>
/// Entry point for the current user. It delegates to the get-current-user use case.
/// </summary>
internal class UserService(GetCurrentUserUseCase getCurrentUser) : IUserService
{
    public Task<UserDto> GetCurrentAsync(CancellationToken cancellationToken) => getCurrentUser.ExecuteAsync(cancellationToken);
}
