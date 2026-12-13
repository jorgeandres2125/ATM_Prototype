import { CurrencyPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { Account } from '../../../domain/models/account';

const DEFAULT_ACCOUNT_ICON = 'account_balance';
const ACCOUNT_ICONS: readonly (readonly [keyword: string, icon: string])[] = [
  ['saving', 'savings'],
  ['checking', 'account_balance_wallet'],
  ['invest', 'trending_up'],
  ['travel', 'flight'],
];

/** The user's accounts as selectable cards with their balances. It emits the account the user selects. */
@Component({
  selector: 'app-account-list',
  imports: [CurrencyPipe, MatIconModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <ul class="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4" aria-label="Accounts">
      @for (account of accounts(); track account.id) {
        @let selected = account.id === selectedAccountId();
        <li>
          <button
            type="button"
            class="card-surface flex w-full flex-col gap-3 p-4 text-left transition-[background-color,box-shadow,border-color] duration-150 hover:bg-hover"
            [class.ring-2]="selected"
            [class.ring-accent]="selected"
            [class.bg-hover]="selected"
            [attr.aria-pressed]="selected"
            [attr.aria-label]="account.name + ', account ' + account.number + ', balance ' + (account.balance | currency: 'USD')"
            (click)="accountSelected.emit(account.id)"
          >
            <span class="flex items-center justify-between gap-2">
              <span class="flex items-center gap-2.5 text-sm font-medium text-fg">
                <span
                  class="flex h-8 w-8 shrink-0 items-center justify-center rounded-md transition-colors duration-150"
                  [class.bg-accent-soft]="selected"
                  [class.text-accent-text]="selected"
                  [class.bg-surface]="!selected"
                  [class.text-fg-muted]="!selected"
                  aria-hidden="true"
                >
                  <mat-icon class="!h-[18px] !w-[18px] !text-[18px] !leading-[18px]" [class.icon-filled]="selected">{{ accountIcon(account) }}</mat-icon>
                </span>
                {{ account.name }}
              </span>
              <span class="text-xs tabular-nums text-fg-muted">No. {{ account.number }}</span>
            </span>
            <span class="text-2xl font-semibold tracking-tight tabular-nums text-fg">
              {{ account.balance | currency: 'USD' }}
            </span>
          </button>
        </li>
      }
    </ul>
  `,
})
export class AccountList {
  readonly accounts = input.required<readonly Account[]>();
  readonly selectedAccountId = input<string | null>(null);
  readonly accountSelected = output<string>();

  protected accountIcon(account: Account): string {
    const name = account.name.toLowerCase();
    return ACCOUNT_ICONS.find(([keyword]) => name.includes(keyword))?.[1] ?? DEFAULT_ACCOUNT_ICON;
  }
}
