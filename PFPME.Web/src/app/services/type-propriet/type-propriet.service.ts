import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { TypeProprietaire } from '../../models/type-proprietaire.model';
import { API_TYPE_PROPRIETAIRE, API_ENDPOINTS } from '../../app.constants';

@Injectable({
  providedIn: 'root'
})
export class TypeProprietaireService {
  private apiUrlRead = API_TYPE_PROPRIETAIRE.READ;
  private apiUrlWrite = API_TYPE_PROPRIETAIRE.WRITE;
  private apiUrlDelete = API_TYPE_PROPRIETAIRE.DELETE;

  constructor(private http: HttpClient) { }

  private handleError(error: any): Observable<never> {
    console.error('An error occurred:', error);
    return throwError(() => ({
      message: 'An error occurred. Please try again later.',
      details: error.message || error
    }));
  }

  /**
   * Gets all type proprietaires.
   */
  getAllTypeProprietaires(): Observable<TypeProprietaire[]> {
    return this.http.get<any>(`${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_TOUS}`).pipe(
      map(response => response.$values || []),
      catchError(this.handleError)
    );
  }

  /**
   * Gets a type proprietaire by its ID.
   */
  getTypeProprietaireById(id: number): Observable<TypeProprietaire> {
    return this.http.get<TypeProprietaire>(`${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_PAR_ID}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Gets a type proprietaire by its code.
   */
  getTypeProprietaireByCode(code: string): Observable<TypeProprietaire> {
    return this.http.get<TypeProprietaire>(`${this.apiUrlRead}/obtenir-code/${code}`).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Gets the redirect route based on type code.
   * Combined logic from two implementations.
   */
  getRedirectRoute(typeCode: string): string {
    switch (typeCode) {
      case 'PME':
        return '/pme-dashboard'; // corrigé pour conserver la bonne route
      case 'INV':
        return '/investor-dashboard';
      case 'AUT':
        return '/parameters/status';
      case 'GAR':
        return '/garant';
      default:
        return '/'; // valeur par défaut définie précédemment
    }
  }

  /**
   * Adds a new type proprietaire.
   */
  addTypeProprietaire(typeProprietaire: TypeProprietaire): Observable<TypeProprietaire> {
    return this.http.post<TypeProprietaire>(`${this.apiUrlWrite}${API_ENDPOINTS.AJOUTER}`, typeProprietaire).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Updates an existing type proprietaire.
   */
  updateTypeProprietaire(typeProprietaire: TypeProprietaire): Observable<TypeProprietaire> {
    return this.http.put<TypeProprietaire>(`${this.apiUrlWrite}${API_ENDPOINTS.MODIFIER}`, typeProprietaire).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Deletes a type proprietaire by its ID.
   */
  deleteTypeProprietaireById(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrlDelete}${API_ENDPOINTS.SUPPRIMER}/${id}`).pipe(
      catchError(this.handleError)
    );
  }
}
