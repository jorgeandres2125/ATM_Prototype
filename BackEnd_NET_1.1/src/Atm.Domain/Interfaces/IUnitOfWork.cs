namespace Atm.Domain.Interfaces;

/// <summary>
/// Saves every pending change of an operation atomically: all or nothing.
/// </summary>
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
