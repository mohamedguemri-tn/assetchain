import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, catchError, map, tap, throwError } from 'rxjs';

interface LoginResponse {
  id: string;
  email: string;
  proprietaireId?: string;
  typeProprietaire?: string;
  token?: string;
}

interface RegisterResponse {
  id: string;
  email: string;
  proprietaireId: string;
  typeProprietaire: string;
}

interface UserData {
  id: string;
  email: string;
  proprietaireId?: string;
  typeProprietaire: string;
  token?: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7202/api';
  private currentUserSubject = new BehaviorSubject<UserData | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(
    private http: HttpClient,
    private router: Router
  ) {
    this.initializeAuthState();
  }

  private initializeAuthState(): void {
    const userData = localStorage.getItem('auth_token');
    if (userData) {
      this.currentUserSubject.next(JSON.parse(userData));
    }
  }

  login(email: string, password: string): Observable<void> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/Login`, { email, password }).pipe(
      tap(response => this.handleAuthResponse(response)),
      map(() => undefined),
      catchError(this.handleError)
    );
  }

  register(email: string, password: string, nomAbreger: string): Observable<void> {
    return this.http.post<RegisterResponse>(`${this.apiUrl}/Register`, {
      email,
      password,
      nomAbreger
    }).pipe(
      map(() => undefined),
      catchError(this.handleError)
    );
  }

  private handleAuthResponse(response: LoginResponse | RegisterResponse): void {
    const userData: UserData = {
      id: response.id,
      email: response.email,
      proprietaireId: response.proprietaireId,
      typeProprietaire: response.typeProprietaire || 'PME',
      token: 'token' in response ? response.token : undefined
    };

    localStorage.setItem('user_token', userData.token || 'logged_in');
    localStorage.setItem('user_data', JSON.stringify(userData));
    this.currentUserSubject.next(userData);
    this.redirectBasedOnUserType(userData.typeProprietaire);
  }

  private redirectBasedOnUserType(userType: string): void {
    const route = this.getRouteByUserType(userType);
    this.router.navigateByUrl(route);
  }

  private getRouteByUserType(userType: string): string {
    switch (userType) {
      case 'GERANT_PME': return '/pme-dashboard';
      case 'INV': return '/investor-dashboard';
      case 'AUT': return '/parameters/status';
      case 'GAR': return '/garant';
      default: return '/';
    }
  }

  isLoggedIn(): boolean {
    return !!this.currentUserSubject.value;
  }

  getUserType(): string {
    return this.currentUserSubject.value?.typeProprietaire || '';
  }

  logout(): void {
    localStorage.removeItem('user_token');
    localStorage.removeItem('user_data');
    this.currentUserSubject.next(null);
    this.router.navigate(['/auth/login']);
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'Une erreur inconnue est survenue';

    if (error.error instanceof ErrorEvent) {
      // Erreur côté client (par exemple, réseau)
      errorMessage = `Erreur: ${error.error.message}`;
    } else {
      // Erreur côté serveur
      if (error.error) {
        if (typeof error.error === 'string') {
          // Si l'erreur est une chaîne de texte brut
          errorMessage = error.error;
        } else if (error.error.message) {
          // Si l'erreur est un objet JSON avec une propriété message
          errorMessage = error.error.message; // Ex: "Mot de passe incorrect."
        }
      }

      // Gestion basée sur le statut HTTP (si aucun message spécifique n'est trouvé)
      if (!errorMessage || errorMessage === 'Une erreur inconnue est survenue') {
        switch (error.status) {
          case 401:
            errorMessage = 'Email ou mot de passe incorrect';
            break;
          case 409:
            errorMessage = 'Cet email est déjà utilisé';
            break;
          case 404:
            errorMessage = 'Organisme non trouvé';
            break;
          default:
            errorMessage = `Erreur ${error.status}: ${error.message}`;
        }
      }
    }

    return throwError(() => new Error(errorMessage));
  }
}
