import { Account } from './account';

export interface User {
  readonly id: string;
  readonly name: string;
  readonly email: string;
  readonly accounts: readonly Account[];
  readonly totalBalance: number;
}
