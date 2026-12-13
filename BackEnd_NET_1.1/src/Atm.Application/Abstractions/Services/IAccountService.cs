using Atm.Application.DTOs;

namespace Atm.Application.Abstractions.Services;

/// <summary>
/// The current user's accounts: the paged list, money operations and history. Each money operation returns the transaction it recorded.
/// </summary>
public interface IAccountService
{
    Task<PagedResultDto<AccountDto>> GetAccountsAsync(GetAccountsRequestDto request, CancellationToken cancellationToken);

    Task<TransactionDto> DepositAsync(DepositRequestDto request, CancellationToken cancellationToken);

    Task<TransactionDto> WithdrawAsync(WithdrawRequestDto request, CancellationToken cancellationToken);

    Task<PagedResultDto<TransactionDto>> GetTransactionsAsync(GetTransactionsRequestDto request, CancellationToken cancellationToken);
}
