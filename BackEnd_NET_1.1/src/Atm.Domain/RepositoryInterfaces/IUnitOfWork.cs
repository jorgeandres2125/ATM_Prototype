namespace Atm.Domain.RepositoryInterfaces;

/// <summary>
/// Saves every pending change of an operation atomically: all or nothing.
/// </summary>
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
