import { HttpInterceptorFn, HttpRequest, HttpHandlerFn, HttpEvent } from '@angular/common/http';
import { inject } from '@angular/core';
import { Observable, of, BehaviorSubject } from 'rxjs';
import { switchMap, catchError, tap, filter, take } from 'rxjs/operators';
import { AuthService } from './auth.service';

// Subject to manage refresh token in progress
const refreshInProgress = new BehaviorSubject<boolean>(false);
let refreshTokenObservable: Observable<any> | null = null;

export const authInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn): Observable<HttpEvent<unknown>> => {
  const authService = inject(AuthService);

  // Skip interceptor logic for /token/refresh and /login requests
  if (req.url.includes('/token/refresh') || req.url.includes('/auth/login')) {
    
    return next(req);
  }

  const token = authService.getToken();
  if (!token)
    return next(req);
  
  
  
  

  // Case 1: Valid token, attach it and proceed
  if (token && !authService.isTokenExpired(token)) {
    
    const cloned = req.clone({
      headers: req.headers.set('Authorization', `Bearer ${token}`)
    });
    return next(cloned);
  }

  // Case 2: No token or expired token, attempt refresh
  

  // If a refresh is already in progress, wait for it to complete
  if (refreshInProgress.value) {
    
    return refreshInProgress.pipe(
      filter(inProgress => !inProgress), // Wait until refresh completes
      take(1), // Take only the first emission
      switchMap(() => {
        const newToken = authService.getToken();
        if (!newToken) {
          console.error('INTERCEPTOR: No new token after refresh');
          authService.logout();
          return next(req);
        }
        
        const cloned = req.clone({
          headers: req.headers.set('Authorization', `Bearer ${newToken}`)
        });
        return next(cloned);
      })
    );
  }

  // Start a new refresh
  
  refreshInProgress.next(true);
  refreshTokenObservable = authService.refreshToken().pipe(
    tap(response => {
      
      refreshInProgress.next(false);
      refreshTokenObservable = null;
    }),
    catchError(err => {
      console.error('INTERCEPTOR: Refresh error:', err);
      console.error('Error status:', err.status);
      console.error('Error details:', JSON.stringify(err.error, null, 2));
      refreshInProgress.next(false);
      refreshTokenObservable = null;
      authService.logout();
      return next(req);
    })
  );

  return refreshTokenObservable.pipe(
    switchMap(response => {
      if (!response) {
        
        authService.logout();
        return next(req);
      }
      
      const newToken = authService.getToken();
      if (!newToken) {
        console.error('INTERCEPTOR: No new token available');
        authService.logout();
        return next(req);
      }
      
      const cloned = req.clone({
        headers: req.headers.set('Authorization', `Bearer ${newToken}`)
      });
      
      return next(cloned);
    })
  );
};