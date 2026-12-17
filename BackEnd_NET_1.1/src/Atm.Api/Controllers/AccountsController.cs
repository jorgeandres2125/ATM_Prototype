using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Atm.Api.Endpoints;
using Atm.Api.HttpRequests;
using Atm.Application.Abstractions.Services;
using Atm.Application.DTOs;

namespace Atm.Api.Controllers;

/// <summary>
/// The current user's accounts: the paged list, and the money operations and history of one account. Each money operation creates a transaction.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route(ApiRoutes.Accounts)]
[Produces("application/json")]
public class AccountsController(IAccountService accounts) : ControllerBase
{
    /// <summary>Returns one page of the current user's accounts with their balances, ordered by number.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResultDto<AccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResultDto<AccountDto>>> GetAccountsAsync(
        [FromQuery] PageRequest request,
        CancellationToken cancellationToken) =>
        Ok(await accounts.GetAccountsAsync(request.ToAccountsQuery(), cancellationToken));

    /// <summary>Returns one page of the account history, newest first.</summary>
    [HttpGet(ApiRoutes.AccountTransactions)]
    [ProducesResponseType<PagedResultDto<TransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResultDto<TransactionDto>>> GetTransactionsAsync(
        Guid id,
        [FromQuery] PageRequest request,
        CancellationToken cancellationToken) =>
        Ok(await accounts.GetTransactionsAsync(request.ToTransactionsQuery(id), cancellationToken));

    /// <summary>Deposits an amount into the account. The response BalanceAfter is the new balance.</summary>
    [HttpPost(ApiRoutes.AccountDeposits)]
    [ProducesResponseType<TransactionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransactionDto>> DepositAsync(
        Guid id,
        AmountRequest request,
        CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await accounts.DepositAsync(request.ToDepositCommand(id), cancellationToken));

    /// <summary>Withdraws an amount from the account if the balance covers it. The response BalanceAfter is the new balance.</summary>
    [HttpPost(ApiRoutes.AccountWithdrawals)]
    [ProducesResponseType<TransactionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransactionDto>> WithdrawAsync(
        Guid id,
        AmountRequest request,
        CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await accounts.WithdrawAsync(request.ToWithdrawCommand(id), cancellationToken));
}
