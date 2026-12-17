using Atm.Domain.Entities;

namespace Atm.Domain.RepositoryInterfaces;

/// <summary>
/// Appends transactions to the ledger. There are no update or delete operations on purpose.
/// </summary>
public interface ITransactionRepository
{
    void Add(Transaction transaction);
}
