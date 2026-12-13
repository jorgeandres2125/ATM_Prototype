import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { ApiError, errorKind, isConnectionError } from '../../errors/api-error';
import { ErrorKindEnum } from '../../errors/error-kind-enum';

const COPIED_RESET_MS = 2000;

/**
 * Centered error dialog with a title bar, the detail and actions. The title bar color tells the kind of error:
 * amber for a broken business rule the user can fix, red for a technical or connection problem.
 * Technical errors show the incident ID so the user can report it.
 */
@Component({
  selector: 'app-error-dialog',
  imports: [MatDialogModule, MatIconModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './error-dialog.html',
})
export class ErrorDialog {
  protected readonly error = inject<ApiError>(MAT_DIALOG_DATA);
  protected readonly isRuleViolation = errorKind(this.error) === ErrorKindEnum.RuleViolation;
  protected readonly kindLabel = this.isRuleViolation
    ? 'Rule violation'
    : isConnectionError(this.error)
      ? 'Connection error'
      : 'Technical error';
  protected readonly icon = this.isRuleViolation ? 'gpp_maybe' : isConnectionError(this.error) ? 'cloud_off' : 'error';
  protected readonly fieldErrors = Object.entries(this.error.fieldErrors).flatMap(([, messages]) => messages);
  protected readonly detail = computed(() => this.error.detail ?? 'The request could not be completed.');
  protected readonly copied = signal(false);

  protected async copyIncidentId(): Promise<void> {
    if (!this.error.incidentId) {
      return;
    }

    await navigator.clipboard.writeText(this.error.incidentId);
    this.copied.set(true);
    setTimeout(() => this.copied.set(false), COPIED_RESET_MS);
  }
}
