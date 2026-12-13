namespace Atm.Domain.Enums;

/// <summary>
/// Kind of balance change recorded by a transaction.
/// </summary>
public enum TransactionTypeEnum
{
    Deposit,
    Withdrawal,
    TransferIn,
    TransferOut,
}
