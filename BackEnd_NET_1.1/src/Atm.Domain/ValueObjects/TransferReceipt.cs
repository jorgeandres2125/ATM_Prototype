using Atm.Domain.Entities;

namespace Atm.Domain.ValueObjects;

/// <summary>
/// Result of a transfer: the debit on the source account and the credit on the destination account,
/// linked by the same transfer identifier.
/// </summary>
public record class TransferReceipt(Guid TransferId, Transaction Debit, Transaction Credit);
