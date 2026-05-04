import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_Statut, API_ENDPOINTS } from '../../app.constants';
import { Statut } from '../../models/statut.model';

@Injectable({
  providedIn: 'root'
})
export class StatutService {
  constructor(private http: HttpClient) { }

  /**
   * Handles HTTP errors and returns a user-friendly error message.
   * @param error - The error object.
   * @returns An Observable that emits an error.
   */
  private handleError(error: any): Observable<never> {
    console.error('An error occurred:', error);
    return throwError(() => ({
      message: 'An error occurred. Please try again later.',
      details: error.message || error
    }));
  }

  /**
   * Gets all statuts.
   * @returns An Observable of the list of statuts.
   */
  getStatuts(): Observable<Statut[]> {
    return this.http.get<any>(`${API_Statut.READ}${API_ENDPOINTS.OBTENIR_TOUS}`).pipe(
      map((response) => {
        console.log('API Response:', response); // Debug: Inspect the structure
        return response.$values || []; // Extract the $values array
      }),
      catchError(this.handleError)
    );
  }

  /**
   * Gets statuts by object.
   * @param objet - The object to filter by.
   * @returns An Observable of the list of statuts.
   */
  getStatutsbyobj(objet: string): Observable<Statut[]> {
    return this.http.get<any>(`${API_Statut.READ}/obtenir-objet/${objet}`).pipe(
      map((response) => {
        console.log('API Response:', response); // Debug: Inspect the structure
        return response.$values || []; // Extract the $values array
      }),
      catchError(this.handleError)
    );
  }

  /**
   * Adds a new statut.
   * @param statut - The statut object to add.
   * @returns An Observable of the added statut.
   */
  addStatut(statut: Statut): Observable<Statut> {
    return this.http.post<Statut>(`${API_Statut.WRITE}${API_ENDPOINTS.AJOUTER}`, statut).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Updates an existing statut.
   * @param statut - The statut object to update.
   * @returns An Observable of the updated statut.
   */
  updateStatut(statut: Statut): Observable<Statut> {
    return this.http.put<Statut>(`${API_Statut.WRITE}${API_ENDPOINTS.MODIFIER}`, statut).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Deletes a statut by its code.
   * @param code - The code of the statut to delete.
   * @returns An Observable of void.
   */
  deleteStatut(code: string): Observable<void> {
    return this.http.delete<void>(`${API_Statut.DELETE}${API_ENDPOINTS.SUPPRIMER}/${code}`).pipe(
      catchError(this.handleError)
    );
  }
}
