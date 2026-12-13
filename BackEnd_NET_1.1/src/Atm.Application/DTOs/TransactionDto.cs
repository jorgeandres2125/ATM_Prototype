using Atm.Domain.Enums;

namespace Atm.Application.DTOs;

/// <summary>
/// Ledger entry. <see cref="BalanceAfter"/> is the account balance right after the operation.
/// </summary>
public record class TransactionDto(
    Guid Id,
    Guid AccountId,
    TransactionTypeEnum Type,
    decimal Amount,
    decimal BalanceAfter,
    Guid? TransferId,
    Guid? CounterpartyAccountId,
    DateTime CreatedAt);
