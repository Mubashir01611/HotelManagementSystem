import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthServiceService } from './_service/auth-service.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = localStorage.getItem('token');
  if (!token) {
    return next(req);
  }

  const auth = inject(AuthServiceService);
  const router = inject(Router);
  const cloned = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });

  return next(cloned).pipe(
    catchError((err: HttpErrorResponse) => {
      // The API rejected our token (expired or revoked): end the session and ask the user to sign in again.
      if (err.status === 401 && !router.url.startsWith('/login')) {
        auth.expireSession(router.url);
      }
      return throwError(() => err);
    })
  );
};
