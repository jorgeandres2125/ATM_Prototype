import { ApiError } from '../errors/api-error';

export abstract class Notifier {
  abstract success(message: string): void;

  abstract error(error: ApiError): void;
}
