import { CurrencyPipe, DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { TransactionTypeEnum } from '../../../domain/enums/transaction-type-enum';
import { Account } from '../../../domain/models/account';
import { PagedResult } from '../../../domain/models/paged-result';
import { Transaction, isCredit } from '../../../domain/models/transaction';

const TYPE_ICONS: Record<TransactionTypeEnum, string> = {
  [TransactionTypeEnum.Deposit]: 'arrow_downward',
  [TransactionTypeEnum.Withdrawal]: 'arrow_upward',
  [TransactionTypeEnum.TransferIn]: 'swap_horiz',
  [TransactionTypeEnum.TransferOut]: 'swap_horiz',
};

const TYPE_LABELS: Record<TransactionTypeEnum, string> = {
  [TransactionTypeEnum.Deposit]: 'Deposit',
  [TransactionTypeEnum.Withdrawal]: 'Withdrawal',
  [TransactionTypeEnum.TransferIn]: 'Transfer in',
  [TransactionTypeEnum.TransferOut]: 'Transfer out',
};

/** Paged history of one account, newest first. It emits the page the user asks for. */
@Component({
  selector: 'app-transaction-history',
  imports: [CurrencyPipe, DatePipe, MatIconModule, MatPaginatorModule, MatProgressBarModule, MatTableModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './transaction-history.html',
  styles: `
    @media (max-width: 639px) {
      .mat-mdc-header-cell,
      .mat-mdc-cell {
        padding-inline: 6px;
      }
    }
  `,
})
export class TransactionHistory {
  readonly page = input<PagedResult<Transaction> | null>(null);
  readonly loading = input(false);
  readonly failed = input(false);
  readonly accounts = input<readonly Account[]>([]);
  readonly pageChange = output<PageEvent>();
  readonly retry = output<void>();

  protected readonly columns = ['createdAt', 'type', 'counterparty', 'amount', 'balanceAfter'];
  protected readonly pageSizeOptions = [10, 20];
  protected readonly items = computed(() => this.page()?.items ?? []);
  protected readonly skeletonRows = [1, 2, 3, 4, 5];
  protected readonly isCredit = isCredit;

  protected typeIcon(transaction: Transaction): string {
    return TYPE_ICONS[transaction.type];
  }

  protected typeLabel(transaction: Transaction): string {
    return TYPE_LABELS[transaction.type];
  }

  protected counterparty(transaction: Transaction): string {
    if (!transaction.counterpartyAccountId) {
      return '';
    }

    const account = this.accounts().find((candidate) => candidate.id === transaction.counterpartyAccountId);
    return account ? `${account.name} (${account.number})` : '';
  }
}
