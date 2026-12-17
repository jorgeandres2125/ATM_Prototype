using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Atm.Api.Endpoints;
using Atm.Application.Abstractions.Services;
using Atm.Application.DTOs;

namespace Atm.Api.Controllers;

/// <summary>
/// The current user and their accounts.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route(ApiRoutes.Users)]
[Produces("application/json")]
public class UsersController(IUserService users) : ControllerBase
{
    /// <summary>Returns the current user with their accounts, each balance and the total balance.</summary>
    [HttpGet(ApiRoutes.CurrentUser)]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetCurrentAsync(CancellationToken cancellationToken) =>
        Ok(await users.GetCurrentAsync(cancellationToken));
}
