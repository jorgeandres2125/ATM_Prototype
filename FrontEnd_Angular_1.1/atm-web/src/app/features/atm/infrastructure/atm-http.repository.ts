import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { PagedResult } from '../domain/models/paged-result';
import { Transaction, TransferResult } from '../domain/models/transaction';
import { User } from '../domain/models/user';
import { AtmRepository } from '../domain/repositories/atm-repository';

/** AtmRepository implemented over the ATM REST API with HttpClient. It holds no state. */
@Injectable()
export class AtmHttpRepository extends AtmRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiBaseUrl;

  getCurrentUser(): Observable<User> {
    return this.http.get<User>(`${this.baseUrl}/users/me`);
  }

  getTransactions(accountId: string, page: number, pageSize: number): Observable<PagedResult<Transaction>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<PagedResult<Transaction>>(`${this.baseUrl}/accounts/${accountId}/transactions`, {
      params,
    });
  }

  deposit(accountId: string, amount: number): Observable<Transaction> {
    return this.http.post<Transaction>(`${this.baseUrl}/accounts/${accountId}/deposits`, { amount });
  }

  withdraw(accountId: string, amount: number): Observable<Transaction> {
    return this.http.post<Transaction>(`${this.baseUrl}/accounts/${accountId}/withdrawals`, { amount });
  }

  transfer(sourceAccountId: string, destinationAccountId: string, amount: number): Observable<TransferResult> {
    return this.http.post<TransferResult>(`${this.baseUrl}/transfers`, {
      sourceAccountId,
      destinationAccountId,
      amount,
    });
  }
}
