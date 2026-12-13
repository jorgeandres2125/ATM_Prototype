import { Injectable, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable, Subject, catchError, firstValueFrom, of, switchMap, tap } from 'rxjs';
import { isApiError } from '../../../core/errors/api-error';
import { Notifier } from '../../../core/notifications/notifier';
import { Account } from '../domain/models/account';
import { PagedResult } from '../domain/models/paged-result';
import { Transaction } from '../domain/models/transaction';
import { User } from '../domain/models/user';
import { AtmRepository } from '../domain/repositories/atm-repository';

const FIRST_PAGE = 1;
const DEFAULT_HISTORY_PAGE_SIZE = 10;
const STALE_DATA_STATUSES = [404, 409];
const money = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' });

interface HistoryQuery {
  readonly accountId: string;
  readonly page: number;
  readonly pageSize: number;
}

/**
 * State of the ATM screen kept in signals: the user with their balances, the selected account,
 * its history page and the money operations. Components only read these signals and call its methods.
 * Business rules stay in the API; after each operation the balances and history are read again from it.
 * It depends only on the AtmRepository and Notifier ports; provideAtm binds them for the ATM route.
 */
@Injectable()
export class AtmStateService {
  private readonly repository = inject(AtmRepository);
  private readonly notifier = inject(Notifier);
  private readonly historyQueries = new Subject<HistoryQuery>();

  private readonly userState = signal<User | null>(null);
  private readonly userLoadingState = signal(false);
  private readonly loadFailedState = signal(false);
  private readonly selectedAccountIdState = signal<string | null>(null);
  private readonly historyState = signal<PagedResult<Transaction> | null>(null);
  private readonly historyLoadingState = signal(false);
  private readonly historyFailedState = signal(false);
  private lastHistoryQuery: HistoryQuery | null = null;
  private readonly submittingState = signal(false);

  readonly user = this.userState.asReadonly();
  readonly userLoading = this.userLoadingState.asReadonly();
  readonly loadFailed = this.loadFailedState.asReadonly();
  readonly history = this.historyState.asReadonly();
  readonly historyLoading = this.historyLoadingState.asReadonly();
  readonly historyFailed = this.historyFailedState.asReadonly();
  readonly submitting = this.submittingState.asReadonly();

  readonly accounts = computed(() => this.userState()?.accounts ?? []);
  readonly selectedAccount = computed(
    () => this.accounts().find((account) => account.id === this.selectedAccountIdState()) ?? null,
  );
  readonly destinationAccounts = computed(() =>
    this.accounts().filter((account) => account.id !== this.selectedAccountIdState()),
  );

  constructor() {
    this.historyQueries
      .pipe(
        tap(() => {
          this.historyLoadingState.set(true);
          this.historyFailedState.set(false);
        }),
        switchMap((query) =>
          this.repository.getTransactions(query.accountId, query.page, query.pageSize).pipe(catchError(() => of(null))),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((page) => {
        this.historyLoadingState.set(false);
        if (page) {
          this.historyState.set(page);
        } else {
          this.historyFailedState.set(true);
        }
      });
  }

  async load(): Promise<void> {
    this.userLoadingState.set(true);
    this.loadFailedState.set(false);

    try {
      const user = await firstValueFrom(this.repository.getCurrentUser());
      this.userState.set(user);

      const selectedId = this.selectedAccountIdState();
      if (!user.accounts.some((account) => account.id === selectedId) && user.accounts.length > 0) {
        this.selectAccount(user.accounts[0].id);
      }
    } catch {
      this.loadFailedState.set(true);
    } finally {
      this.userLoadingState.set(false);
    }
  }

  selectAccount(accountId: string): void {
    const pageSize = this.historyState()?.pageSize ?? DEFAULT_HISTORY_PAGE_SIZE;
    this.selectedAccountIdState.set(accountId);
    this.historyState.set(null);
    this.queryHistory({ accountId, page: FIRST_PAGE, pageSize });
  }

  changeHistoryPage(page: number, pageSize: number): void {
    const accountId = this.selectedAccountIdState();
    if (accountId) {
      this.queryHistory({ accountId, page, pageSize });
    }
  }

  async deposit(amount: number): Promise<void> {
    const account = this.requireSelectedAccount();
    const transaction = await this.run(this.repository.deposit(account.id, amount));
    this.notifier.success(
      `Deposited ${money.format(amount)} into ${account.name}. New balance: ${money.format(transaction.balanceAfter)}.`,
    );
  }

  async withdraw(amount: number): Promise<void> {
    const account = this.requireSelectedAccount();
    const transaction = await this.run(this.repository.withdraw(account.id, amount));
    this.notifier.success(
      `Withdrew ${money.format(amount)} from ${account.name}. New balance: ${money.format(transaction.balanceAfter)}.`,
    );
  }

  async transfer(destinationAccountId: string, amount: number): Promise<void> {
    const source = this.requireSelectedAccount();
    const destination = this.accounts().find((account) => account.id === destinationAccountId);
    const result = await this.run(this.repository.transfer(source.id, destinationAccountId, amount));
    this.notifier.success(
      `Transferred ${money.format(amount)} from ${source.name} to ${destination?.name ?? 'the destination account'}. ` +
        `New balance: ${money.format(result.debit.balanceAfter)}.`,
    );
  }

  private async run<T>(operation: Observable<T>): Promise<T> {
    this.submittingState.set(true);

    try {
      const result = await firstValueFrom(operation);
      await this.refresh();
      return result;
    } catch (error) {
      if (isApiError(error) && STALE_DATA_STATUSES.includes(error.status)) {
        await this.refresh();
      }
      throw error;
    } finally {
      this.submittingState.set(false);
    }
  }

  private async refresh(): Promise<void> {
    await this.load();
    const accountId = this.selectedAccountIdState();
    if (accountId) {
      this.queryHistory({
        accountId,
        page: FIRST_PAGE,
        pageSize: this.historyState()?.pageSize ?? DEFAULT_HISTORY_PAGE_SIZE,
      });
    }
  }

  retryHistory(): void {
    if (this.lastHistoryQuery) {
      this.queryHistory(this.lastHistoryQuery);
    }
  }

  private queryHistory(query: HistoryQuery): void {
    this.lastHistoryQuery = query;
    this.historyQueries.next(query);
  }

  private requireSelectedAccount(): Account {
    const account = this.selectedAccount();
    if (!account) {
      throw new Error('Select an account first.');
    }
    return account;
  }
}
