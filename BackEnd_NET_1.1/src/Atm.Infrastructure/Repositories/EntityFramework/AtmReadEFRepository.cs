using Mapster;
using Microsoft.EntityFrameworkCore;
using Atm.Application.Abstractions.Repositories;
using Atm.Application.DTOs;
using Atm.Infrastructure.Persistence;

namespace Atm.Infrastructure.Repositories.EntityFramework;

/// <summary>
/// Read-only queries without tracking that project to DTOs with Mapster, so SQL Server returns only the DTO columns.
/// </summary>
internal class AtmReadEFRepository(AtmDbContext context, TypeAdapterConfig mappingConfig) : IAtmReadRepository
{
    public async Task<UserDto?> GetUserWithAccountsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .Where(user => user.Id == userId)
            .Select(user => new { user.Id, user.Name, user.Email })
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return null;
        }

        var accounts = await context.Accounts
            .AsNoTracking()
            .Where(account => account.UserId == userId)
            .OrderBy(account => account.Number)
            .ProjectToType<AccountDto>(mappingConfig)
            .ToListAsync(cancellationToken);

        return new UserDto(user.Id, user.Name, user.Email, accounts);
    }

    public async Task<PagedResultDto<AccountDto>> GetAccountsPageAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var accounts = context.Accounts
            .AsNoTracking()
            .Where(account => account.UserId == userId);

        var totalCount = await accounts.CountAsync(cancellationToken);

        var items = await accounts
            .OrderBy(account => account.Number)
            .ThenBy(account => account.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectToType<AccountDto>(mappingConfig)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<AccountDto>(items, page, pageSize, totalCount);
    }

    public async Task<PagedResultDto<TransactionDto>?> GetTransactionsPageAsync(
        Guid userId,
        Guid accountId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var isOwnAccount = await context.Accounts
            .AsNoTracking()
            .AnyAsync(account => account.Id == accountId && account.UserId == userId, cancellationToken);

        if (!isOwnAccount)
        {
            return null;
        }

        var history = context.Transactions
            .AsNoTracking()
            .Where(transaction => transaction.AccountId == accountId);

        var totalCount = await history.CountAsync(cancellationToken);

        var items = await history
            .OrderByDescending(transaction => transaction.CreatedAt)
            .ThenByDescending(transaction => transaction.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectToType<TransactionDto>(mappingConfig)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<TransactionDto>(items, page, pageSize, totalCount);
    }
}
