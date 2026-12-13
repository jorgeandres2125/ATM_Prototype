import { ChangeDetectionStrategy, Component, OnInit, computed, inject } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { PageEvent } from '@angular/material/paginator';
import { PageHeader, PageStat } from '../../../../../shared/components/page-header/page-header';
import { AtmStateService } from '../../../application/atm-state.service';
import { AccountList } from '../../components/account-list/account-list';
import { OperationPanel } from '../../components/operation-panel/operation-panel';
import { TransactionHistory } from '../../components/transaction-history/transaction-history';

const money = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' });

/** ATM screen: loads the current user and connects the account list, the operation panel and the history to the state. */
@Component({
  selector: 'app-atm-page',
  imports: [MatIconModule, PageHeader, AccountList, OperationPanel, TransactionHistory],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './atm-page.html',
})
export class AtmPage implements OnInit {
  protected readonly state = inject(AtmStateService);
  protected readonly skeletonCards = [1, 2, 3, 4];

  protected readonly subtitle = computed(() => {
    const user = this.state.user();
    return user ? `Signed in as ${user.name} (${user.email})` : null;
  });

  protected readonly stats = computed<readonly PageStat[]>(() => {
    const user = this.state.user();
    if (!user) {
      return [];
    }

    return [
      { value: money.format(user.totalBalance), label: 'total balance', dotClass: 'bg-accent-text' },
      { value: user.accounts.length, label: user.accounts.length === 1 ? 'account' : 'accounts', dotClass: 'bg-fg-subtle' },
    ];
  });

  ngOnInit(): void {
    void this.state.load();
  }

  protected changePage(event: PageEvent): void {
    this.state.changeHistoryPage(event.pageIndex + 1, event.pageSize);
  }
}
