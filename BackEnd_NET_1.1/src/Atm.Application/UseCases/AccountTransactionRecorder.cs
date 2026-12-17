using MapsterMapper;
using Microsoft.Extensions.Logging;
using Atm.Application.DTOs;
using Atm.Domain.Aggregates;
using Atm.Domain.Entities;
using Atm.Domain.RepositoryInterfaces;

namespace Atm.Application.UseCases;

/// <summary>
/// Final step shared by the deposit and withdraw use cases: appends the transaction, saves it with the new balance
/// in one unit of work, logs the operation and returns it as a DTO.
/// </summary>
internal class AccountTransactionRecorder(
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ILogger<AccountTransactionRecorder> logger)
{
    public async Task<TransactionDto> SaveAsync(Account account, Transaction transaction, CancellationToken cancellationToken)
    {
        transactions.Add(transaction);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "{TransactionType} {TransactionId} of {Amount} recorded on account {AccountId}",
            transaction.Type, transaction.Id, transaction.Amount.Amount, account.Id);

        return mapper.Map<TransactionDto>(transaction);
    }
}
