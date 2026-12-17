using Microsoft.EntityFrameworkCore;
using Atm.Domain.Aggregates;
using Atm.Domain.RepositoryInterfaces;
using Atm.Infrastructure.Persistence;

namespace Atm.Infrastructure.Repositories.EntityFramework;

/// <summary>
/// Loads accounts with change tracking so the unit of work saves the new balance and checks its RowVersion.
/// </summary>
internal class AccountEFRepository(AtmDbContext context) : IAccountRepository
{
    public Task<Account?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken) =>
        context.Accounts.FirstOrDefaultAsync(account => account.Id == id, cancellationToken);
}
