import { Injectable, inject } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ApiError } from '../errors/api-error';
import { ErrorDialog } from './error-dialog/error-dialog';
import { Notifier } from './notifier';

const SUCCESS_DURATION_MS = 4000;

/**
 * Notifier implemented with Angular Material: a short snack bar for successes, which should not interrupt,
 * and a centered dialog for errors, which need to be read. Only one error dialog is open at a time.
 */
@Injectable()
export class MaterialNotifier extends Notifier {
  private readonly snackBar = inject(MatSnackBar);
  private readonly dialog = inject(MatDialog);

  success(message: string): void {
    this.snackBar.open(message, 'Close', {
      duration: SUCCESS_DURATION_MS,
      panelClass: 'notification-success',
      politeness: 'polite',
      horizontalPosition: 'end',
      verticalPosition: 'bottom',
    });
  }

  error(error: ApiError): void {
    this.dialog.openDialogs.forEach((open) => open.close());
    this.dialog.open<ErrorDialog, ApiError>(ErrorDialog, {
      data: error,
      width: '560px',
      maxWidth: 'calc(100vw - 32px)',
      role: 'alertdialog',
      ariaLabelledBy: 'error-dialog-title',
      ariaDescribedBy: 'error-dialog-detail',
      autoFocus: 'first-tabbable',
      panelClass: 'error-dialog-panel',
    });
  }
}
