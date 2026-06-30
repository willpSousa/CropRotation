import { HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) =>
  next(req).pipe(
    catchError(err => {
      const message = err?.error?.errors?.[0] ?? err?.error?.type ?? err.message ?? 'Unknown error';
      console.error(`HTTP Error ${err.status}: ${message}`);
      return throwError(() => new Error(message));
    })
  );
