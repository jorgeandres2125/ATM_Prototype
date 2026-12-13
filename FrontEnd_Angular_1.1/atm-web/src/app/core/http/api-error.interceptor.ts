import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { ApiError } from '../errors/api-error';
import { Notifier } from '../notifications/notifier';

interface ProblemDetails {
  readonly code?: string;
  readonly incidentId?: string;
  readonly title?: string;
  readonly detail?: string;
  readonly errors?: Record<string, string[]>;
  readonly traceId?: string;
}

const CONNECTION_ERROR: ApiError = {
  status: 0,
  code: null,
  title: 'Cannot reach the server.',
  detail: 'Check that the API is running and your connection works, then try again.',
  fieldErrors: {},
  traceId: null,
  incidentId: null,
};

export const apiErrorInterceptor: HttpInterceptorFn = (request, next) => {
  const notifier = inject(Notifier);

  return next(request).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse)) {
        return throwError(() => error);
      }

      const apiError = toApiError(error);
      notifier.error(apiError);
      return throwError(() => apiError);
    }),
  );
};

function toApiError(error: HttpErrorResponse): ApiError {
  if (error.status === 0) {
    return CONNECTION_ERROR;
  }

  const problem: ProblemDetails = isProblemDetails(error.error) ? error.error : {};
  return {
    status: error.status,
    code: problem.code ?? null,
    title: problem.title ?? 'An unexpected error occurred.',
    detail: problem.detail ?? null,
    fieldErrors: problem.errors ?? {},
    traceId: problem.traceId ?? null,
    incidentId: problem.incidentId ?? null,
  };
}

function isProblemDetails(body: unknown): body is ProblemDetails {
  return typeof body === 'object' && body !== null && ('title' in body || 'errors' in body);
}
