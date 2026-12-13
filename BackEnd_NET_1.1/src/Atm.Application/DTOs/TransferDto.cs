namespace Atm.Application.DTOs;

/// <summary>
/// Result of a transfer: the debit on the source account and the credit on the destination account.
/// </summary>
public record class TransferDto(Guid TransferId, TransactionDto Debit, TransactionDto Credit);
