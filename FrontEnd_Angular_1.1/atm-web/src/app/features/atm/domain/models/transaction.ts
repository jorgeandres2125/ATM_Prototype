import { TransactionTypeEnum } from '../enums/transaction-type-enum';

export interface Transaction {
  readonly id: string;
  readonly accountId: string;
  readonly type: TransactionTypeEnum;
  readonly amount: number;
  readonly balanceAfter: number;
  readonly transferId: string | null;
  readonly counterpartyAccountId: string | null;
  readonly createdAt: string;
}

export interface TransferResult {
  readonly transferId: string;
  readonly debit: Transaction;
  readonly credit: Transaction;
}

export function isCredit(transaction: Transaction): boolean {
  return (
    transaction.type === TransactionTypeEnum.Deposit ||
    transaction.type === TransactionTypeEnum.TransferIn
  );
}
