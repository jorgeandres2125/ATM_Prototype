import { Observable } from 'rxjs';
import { PagedResult } from '../models/paged-result';
import { Transaction, TransferResult } from '../models/transaction';
import { User } from '../models/user';

export abstract class AtmRepository {
  abstract getCurrentUser(): Observable<User>;

  abstract getTransactions(accountId: string, page: number, pageSize: number): Observable<PagedResult<Transaction>>;

  abstract deposit(accountId: string, amount: number): Observable<Transaction>;

  abstract withdraw(accountId: string, amount: number): Observable<Transaction>;

  abstract transfer(sourceAccountId: string, destinationAccountId: string, amount: number): Observable<TransferResult>;
}
