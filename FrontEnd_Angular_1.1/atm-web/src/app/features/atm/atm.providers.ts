import { Provider } from '@angular/core';
import { AtmStateService } from './application/atm-state.service';
import { AtmRepository } from './domain/repositories/atm-repository';
import { AtmHttpRepository } from './infrastructure/atm-http.repository';

export function provideAtm(): Provider[] {
  return [AtmStateService, { provide: AtmRepository, useClass: AtmHttpRepository }];
}
