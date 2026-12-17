using Atm.Domain.Entities;
using Atm.Domain.RepositoryInterfaces;
using Atm.Infrastructure.Persistence;

namespace Atm.Infrastructure.Repositories.EntityFramework;

/// <summary>
/// Appends transactions to the context; they are inserted with the balance change in the same save.
/// </summary>
internal class TransactionEFRepository(AtmDbContext context) : ITransactionRepository
{
    public void Add(Transaction transaction) => context.Transactions.Add(transaction);
}
