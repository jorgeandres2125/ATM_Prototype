using Atm.Application.Commands;
using Atm.Application.DTOs;
using Atm.Application.Queries;

namespace Atm.Application.Abstractions.Services;

/// <summary>
/// The current user's accounts: the paged list, money operations and history. Each money operation returns the transaction it recorded.
/// </summary>
public interface IAccountService
{
    Task<PagedResultDto<AccountDto>> GetAccountsAsync(GetAccountsQuery query, CancellationToken cancellationToken);

    Task<TransactionDto> DepositAsync(DepositCommand command, CancellationToken cancellationToken);

    Task<TransactionDto> WithdrawAsync(WithdrawCommand command, CancellationToken cancellationToken);

    Task<PagedResultDto<TransactionDto>> GetTransactionsAsync(GetTransactionsQuery query, CancellationToken cancellationToken);
}
