import { ErrorKindEnum } from './error-kind-enum';

export interface ApiError {
  readonly status: number;
  readonly code: string | null;
  readonly title: string;
  readonly detail: string | null;
  readonly fieldErrors: Readonly<Record<string, readonly string[]>>;
  readonly traceId: string | null;
  readonly incidentId: string | null;
}

const CONNECTION_ERROR_STATUS = 0;
const CONFLICT_STATUS = 409;
const SERVER_ERROR_STATUS = 500;

export function errorKind(error: ApiError): ErrorKindEnum {
  return error.status === CONNECTION_ERROR_STATUS ||
    error.status === CONFLICT_STATUS ||
    error.status >= SERVER_ERROR_STATUS
    ? ErrorKindEnum.Technical
    : ErrorKindEnum.RuleViolation;
}

export function isConnectionError(error: ApiError): boolean {
  return error.status === CONNECTION_ERROR_STATUS;
}

export function isApiError(value: unknown): value is ApiError {
  return typeof value === 'object' && value !== null && 'status' in value && 'fieldErrors' in value;
}
