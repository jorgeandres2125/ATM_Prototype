using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Atm.Api.Endpoints;
using Atm.Api.HttpRequests;
using Atm.Application.Abstractions.Services;
using Atm.Application.DTOs;

namespace Atm.Api.Controllers;

/// <summary>
/// Transfers between the two accounts of the current user.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route(ApiRoutes.Transfers)]
[Produces("application/json")]
public class TransfersController(ITransferService transfers) : ControllerBase
{
    /// <summary>Transfers an amount between two accounts of the current user if the source balance covers it.</summary>
    [HttpPost]
    [ProducesResponseType<TransferDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransferDto>> CreateAsync(
        TransferRequest request,
        CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await transfers.TransferAsync(request.ToCommand(), cancellationToken));
}
