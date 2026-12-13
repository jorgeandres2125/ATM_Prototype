import { Routes } from '@angular/router';
import { Shell } from './core/layout/shell/shell';
import { provideAtm } from './features/atm/atm.providers';

export const routes: Routes = [
  {
    path: '',
    component: Shell,
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'accounts' },
      {
        path: 'accounts',
        providers: [provideAtm()],
        loadComponent: () =>
          import('./features/atm/presentation/pages/atm-page/atm-page').then((module) => module.AtmPage),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
