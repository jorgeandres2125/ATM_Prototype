using Atm.Application.DTOs;

namespace Atm.Application.Abstractions.Repositories;

/// <summary>
/// Read side of the system: projects straight to DTOs without loading aggregates or tracking them.
/// The user and history reads return null when the user, or the account of that user, does not exist.
/// </summary>
public interface IAtmReadRepository
{
    Task<UserDto?> GetUserWithAccountsAsync(Guid userId, CancellationToken cancellationToken);

    Task<PagedResultDto<AccountDto>> GetAccountsPageAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken);

    Task<PagedResultDto<TransactionDto>?> GetTransactionsPageAsync(
        Guid userId,
        Guid accountId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
