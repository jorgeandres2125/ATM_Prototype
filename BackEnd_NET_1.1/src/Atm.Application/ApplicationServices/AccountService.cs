using Atm.Application.Abstractions.Services;
using Atm.Application.Commands;
using Atm.Application.DTOs;
using Atm.Application.Queries;
using Atm.Application.UseCases;

namespace Atm.Application.ApplicationServices;

/// <summary>
/// Entry point for the account operations the API exposes. Each method delegates to its use case.
/// </summary>
internal class AccountService(
    GetAccountsUseCase getAccounts,
    DepositUseCase deposit,
    WithdrawUseCase withdraw,
    GetTransactionsUseCase getTransactions) : IAccountService
{
    public Task<PagedResultDto<AccountDto>> GetAccountsAsync(GetAccountsQuery query, CancellationToken cancellationToken) =>
        getAccounts.ExecuteAsync(query, cancellationToken);

    public Task<TransactionDto> DepositAsync(DepositCommand command, CancellationToken cancellationToken) =>
        deposit.ExecuteAsync(command, cancellationToken);

    public Task<TransactionDto> WithdrawAsync(WithdrawCommand command, CancellationToken cancellationToken) =>
        withdraw.ExecuteAsync(command, cancellationToken);

    public Task<PagedResultDto<TransactionDto>> GetTransactionsAsync(GetTransactionsQuery query, CancellationToken cancellationToken) =>
        getTransactions.ExecuteAsync(query, cancellationToken);
}
