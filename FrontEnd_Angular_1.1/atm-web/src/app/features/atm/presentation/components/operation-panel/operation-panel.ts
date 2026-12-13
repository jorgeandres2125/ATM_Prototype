import { CurrencyPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, effect, inject, signal, untracked, viewChild } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  FormGroupDirective,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { isApiError } from '../../../../../core/errors/api-error';
import { AtmStateService } from '../../../application/atm-state.service';
import { OperationTypeEnum } from '../../../domain/enums/operation-type-enum';

const MIN_AMOUNT = 0.01;
const OPERATION_ICONS: Record<OperationTypeEnum, string> = {
  [OperationTypeEnum.Deposit]: 'arrow_downward',
  [OperationTypeEnum.Withdraw]: 'arrow_upward',
  [OperationTypeEnum.Transfer]: 'swap_horiz',
};
const SUBMIT_LABELS: Record<OperationTypeEnum, string> = {
  [OperationTypeEnum.Deposit]: 'Deposit',
  [OperationTypeEnum.Withdraw]: 'Withdraw',
  [OperationTypeEnum.Transfer]: 'Transfer',
};

function atMostTwoDecimals(control: AbstractControl<number | null>): ValidationErrors | null {
  const value = control.value;
  return value === null || /^\d+(\.\d{1,2})?$/.test(String(value)) ? null : { decimals: true };
}

/**
 * Deposit, withdraw or transfer from the selected account. The form only checks the input format;
 * business rules (enough balance, valid transfer) are answered by the API and shown on the fields or as a notification.
 */
@Component({
  selector: 'app-operation-panel',
  imports: [
    CurrencyPipe,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatSelectModule,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './operation-panel.html',
})
export class OperationPanel {
  protected readonly state = inject(AtmStateService);

  protected readonly operationTypes = Object.values(OperationTypeEnum);
  protected readonly operationIcons = OPERATION_ICONS;
  protected readonly operation = signal(OperationTypeEnum.Deposit);
  protected readonly isTransfer = computed(() => this.operation() === OperationTypeEnum.Transfer);
  protected readonly submitLabel = computed(() => SUBMIT_LABELS[this.operation()]);
  protected readonly serverErrors = signal<Readonly<Record<string, string>>>({});
  protected readonly minAmount = MIN_AMOUNT;
  private readonly formDirective = viewChild(FormGroupDirective);

  protected readonly form = new FormGroup({
    amount: new FormControl<number | null>(null, [Validators.required, Validators.min(MIN_AMOUNT), atMostTwoDecimals]),
    destinationAccountId: new FormControl<string | null>({ value: null, disabled: true }, [
      Validators.required,
      (control: AbstractControl<string | null>) => this.differentFromSource(control),
    ]),
  });

  constructor() {
    effect(() => {
      this.state.selectedAccount()?.id;
      untracked(() => this.resetForm());
    });
  }

  protected selectOperation(operation: OperationTypeEnum): void {
    this.operation.set(operation);
    const destination = this.form.controls.destinationAccountId;
    if (operation === OperationTypeEnum.Transfer) {
      destination.enable();
    } else {
      destination.disable();
    }
    this.serverErrors.set({});
  }

  protected async submit(): Promise<void> {
    if (this.form.invalid || this.state.submitting()) {
      this.form.markAllAsTouched();
      return;
    }

    this.serverErrors.set({});
    const amount = this.form.controls.amount.value!;

    try {
      switch (this.operation()) {
        case OperationTypeEnum.Deposit:
          await this.state.deposit(amount);
          break;
        case OperationTypeEnum.Withdraw:
          await this.state.withdraw(amount);
          break;
        case OperationTypeEnum.Transfer:
          await this.state.transfer(this.form.controls.destinationAccountId.value!, amount);
          break;
      }
      this.resetForm();
    } catch (error) {
      if (isApiError(error)) {
        this.applyFieldErrors(error.fieldErrors);
      }
    }
  }

  private differentFromSource(control: AbstractControl<string | null>): ValidationErrors | null {
    return control.value !== null && control.value === this.state.selectedAccount()?.id ? { sameAccount: true } : null;
  }

  private applyFieldErrors(fieldErrors: Readonly<Record<string, readonly string[]>>): void {
    const messages: Record<string, string> = {};
    for (const [field, errors] of Object.entries(fieldErrors)) {
      const control = this.form.get(field);
      if (control && errors.length > 0) {
        messages[field] = errors[0];
        control.setErrors({ server: true });
        control.markAsTouched();
      }
    }
    this.serverErrors.set(messages);
  }

  private resetForm(): void {
    const directive = this.formDirective();
    if (directive) {
      directive.resetForm();
    } else {
      this.form.reset();
    }
    this.serverErrors.set({});
  }
}
