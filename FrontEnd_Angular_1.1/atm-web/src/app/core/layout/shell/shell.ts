import { ChangeDetectionStrategy, Component } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

/**
 * Common frame of every screen: a fixed 280 px sidebar with the navigation on large screens
 * and a compact top bar on mobile and tablet. It only links the sections that exist.
 */
@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, MatIconModule],
  templateUrl: './shell.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Shell {
  protected readonly links = [{ path: '/accounts', label: 'Accounts', icon: 'account_balance_wallet' }] as const;
}
