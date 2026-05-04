import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_TYPE_Actif, API_ENDPOINTS } from '../../app.constants';
import { TypeActif } from '../../models/type-actif.model';

@Injectable({
  providedIn: 'root'
})
export class TypeActifService {

  // Utilisation des constantes d'URL pour TypeActif
  private apiUrlRead = API_TYPE_Actif.READ;
  private apiUrlWrite = API_TYPE_Actif.WRITE;
  private apiUrlDelete = API_TYPE_Actif.DELETE;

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
   * Gets all type actifs.
   * @returns An Observable of the list of type actifs.
   */
  getAllTypeActif(): Observable<TypeActif[]> {
    return this.http.get<any>(`${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_TOUS}`).pipe(
      map((response) => {
        console.log('API Response:', response); // Debug: Inspect the structure
        return response.$values || []; // Extract the $values array
      }),
      catchError(this.handleError)
    );
  }

  /**
   * Gets a type actif by its ID.
   * @param id - The ID of the type actif to retrieve.
   * @returns An Observable of the type actif.
   */
  getTypeActifById(id: number): Observable<TypeActif> {
    return this.http.get<TypeActif>(`${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_PAR_ID}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Adds a new type actif.
   * @param typeActif - The type actif object to add.
   * @returns An Observable of the added type actif.
   */
  addTypeActif(typeActif: TypeActif): Observable<TypeActif> {
    return this.http.post<TypeActif>(`${this.apiUrlWrite}${API_ENDPOINTS.AJOUTER}`, typeActif).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Updates an existing type actif.
   * @param typeActif - The type actif object to update.
   * @returns An Observable of the updated type actif.
   */
  updateTypeActif(typeActif: TypeActif): Observable<TypeActif> {
    return this.http.put<TypeActif>(`${this.apiUrlWrite}${API_ENDPOINTS.MODIFIER}`, typeActif).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Deletes a type actif by its ID.
   * @param id - The ID of the type actif to delete.
   * @returns An Observable of void.
   */
  deleteTypeActifById(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrlDelete}${API_ENDPOINTS.SUPPRIMER}/${id}`).pipe(
      catchError(this.handleError)
    );
  }
}
