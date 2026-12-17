using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Atm.Application.Exceptions;
using Atm.Domain.RepositoryInterfaces;

namespace Atm.Infrastructure.Persistence;

/// <summary>
/// Saves all pending changes in one database transaction and translates a concurrent change or a violated
/// CHECK or foreign key into <see cref="ConflictException"/>, so the API answers 409 and nothing is saved.
/// The original exception travels inside it, and the global handler logs it.
/// </summary>
internal class UnitOfWork(AtmDbContext context) : IUnitOfWork
{
    private const int ConstraintViolation = 547;

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConflictException("The account was changed by another operation. Reload it and try again.", exception);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: ConstraintViolation })
        {
            throw new ConflictException("The operation violates a data integrity rule.", exception);
        }
    }
}
