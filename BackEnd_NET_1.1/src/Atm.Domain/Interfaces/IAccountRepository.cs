using Atm.Domain.Entities;

namespace Atm.Domain.Interfaces;

/// <summary>
/// Loads accounts to modify them. Changes are saved through the unit of work.
/// </summary>
public interface IAccountRepository
{
    Task<Account?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken);
}
