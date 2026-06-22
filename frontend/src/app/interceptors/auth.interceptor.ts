import { HttpInterceptorFn, HttpRequest, HttpHandlerFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError, tap } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn) => {
  const router = inject(Router);
  const authService = inject(AuthService);  
  const xsrfToken = document.cookie
    .split('; ')
    .find(row => row.startsWith('.Almacenera.Antiforgery='))
    ?.split('=')[1];

  let modifiedReq = req.clone({ withCredentials: true });
  
  if (xsrfToken && ['POST', 'PUT', 'DELETE'].includes(req.method)) {
    modifiedReq = modifiedReq.clone({
      setHeaders: {
        'X-XSRF-TOKEN': xsrfToken
      }
    });
  }

  return next(modifiedReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        localStorage.removeItem('userName');
        localStorage.removeItem('userEmail');
        localStorage.removeItem('isLoggedIn');
        
        if (router.url !== '/login') {
          router.navigate(['/login'], { queryParams: { returnUrl: router.url } });
        }
      }
      return throwError(() => error);
    })
  );
};