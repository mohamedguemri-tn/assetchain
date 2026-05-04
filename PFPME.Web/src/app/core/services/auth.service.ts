import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { BehaviorSubject, Observable, of } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private apiUrl = environment.postApiUrl+ '/IdentityUser';

    private authStatusSubject = new BehaviorSubject<boolean>(this.isAuthenticated());
  authStatus$ = this.authStatusSubject.asObservable();

  constructor(private http: HttpClient, private router: Router) {}

login(credentials: { email: string; password: string }) {
  return this.http.post<{ accessToken: string, refreshToken: string }>(`${this.apiUrl}/login`, credentials)
    .pipe(tap(response => {
      localStorage.setItem('auth_token', response.accessToken);
      localStorage.setItem('refresh_token', response.refreshToken);
              this.authStatusSubject.next(true);

    }));
}


refreshToken() {
  const refreshToken = localStorage.getItem('refresh_token');
  const accessToken = localStorage.getItem('auth_token');
  if (!refreshToken || !accessToken) {
    
    
    
    return of(null);
  }

  
  
  
  return this.http.post<{ accessToken: string, refreshToken: string }>(
    `${this.apiUrl}/token/refresh`,
    { AccessToken: accessToken, RefreshToken: refreshToken }
  ).pipe(
    tap(response => {
      
      localStorage.setItem('auth_token', response.accessToken);
      localStorage.setItem('refresh_token', response.refreshToken);
    }),
    catchError(err => {
      console.error('HTTP error during refresh:', err);
      console.error('Error status:', err.status);
      console.error('Error details:', err.error);
      return of(null);
    })
  );
}

isTokenExpired(token: string): boolean {
  if (!token) return true;
  const expiry = JSON.parse(atob(token.split('.')[1])).exp;
  const now = Math.floor(new Date().getTime() / 1000);
  return now > expiry;
}

logout(): void {
  const token = localStorage.getItem('auth_token');
  let sub = '';
  if (token) {
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      sub = payload.sub || ''; 
    } catch (e) {
      console.error('Error parsing token for id:', e);
    }
  }

  this.http.post(`${this.apiUrl}/logout`, { id: sub }).subscribe({
    next: () => {
      
      localStorage.removeItem('auth_token');
      localStorage.removeItem('refresh_token');
              this.authStatusSubject.next(false); 

      this.router.navigate(['/auth/login']);
    },
    error: err => {
      console.error('Logout error:', err);
      console.error('Error status:', err.status);
      console.error('Error details:', JSON.stringify(err.error, null, 2));
      localStorage.removeItem('auth_token');
      localStorage.removeItem('refresh_token');
      this.router.navigate(['/auth/login']);
    }
  });
}


  isAuthenticated(): boolean {
    return !!localStorage.getItem('auth_token');
  }

    getUserName(): string {
    const token = localStorage.getItem('auth_token');
    if (!token) return '';
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return payload.name || payload.email || 'Utilisateur';
    } catch (e) {
      return '';
    }
  }

      getId(): string {
    const token = localStorage.getItem('auth_token');
    if (!token) return '';
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return payload.sub || '0';
    } catch (e) {
      return '';
    }
  }

getRole(): string {
  const token = localStorage.getItem('auth_token');
  if (!token) return '';
  try {
    const payload = JSON.parse(atob(token.split('.')[1]));
    
    // Role from standard claim format used by ASP.NET Core
    const roleClaim = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

    return payload[roleClaim] || 'unknown';
  } catch (e) {
    return '';
  }
}

getPropritId(): string {
  const token = localStorage.getItem('auth_token');
  if (!token) return '';
  try {
    const payload = JSON.parse(atob(token.split('.')[1]));
    
    // Role from standard claim format used by ASP.NET Core
    const roleClaim = 'pfpmepropritid';

    return payload[roleClaim] || 'unknown';
  } catch (e) {
    return '';
  }
}


  getToken(): string | null {
    
    return localStorage.getItem('auth_token');
  }

signup(formData: FormData) {
  return this.http.post(`${this.apiUrl}/register`, formData);
}

forgotPassword(email: any): Observable<any> {
  return this.http.post<any>(`${this.apiUrl}/request-password-reset`,{email})
}

resetPassword(payload: { userId: string, token: string, newPassword: string }): Observable<any> {
  return this.http.post(`${this.apiUrl}/reset-password`, payload);
}



}
