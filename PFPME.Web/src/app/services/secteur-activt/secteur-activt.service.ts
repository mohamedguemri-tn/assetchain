import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { SecteurActivite } from '../../models/secteur-activite.model';
import { API_SECTEUR_ACTIVITE, API_ENDPOINTS } from '../../app.constants';

@Injectable({
  providedIn: 'root'
})
export class SecteurActiviteService {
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
   * Gets all secteurs.
   * @returns An Observable of the list of secteurs.
   */
  getAllSecteurs(): Observable<SecteurActivite[]> {
    return this.http.get<any>(`${API_SECTEUR_ACTIVITE.READ}${API_ENDPOINTS.OBTENIR_TOUS}`).pipe(
      map((response) => {
        console.log('API Response:', response); // Debug: Inspect the structure
        return response.$values || []; // Extract the $values array
      }),
      catchError(this.handleError)
    );
  }

  /**
   * Gets a secteur by its ID.
   * @param id - The ID of the secteur to retrieve.
   * @returns An Observable of the secteur.
   */
  getSecteurById(id: number): Observable<SecteurActivite> {
    return this.http.get<SecteurActivite>(`${API_SECTEUR_ACTIVITE.READ}${API_ENDPOINTS.OBTENIR_PAR_ID}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Adds a new secteur.
   * @param secteur - The secteur object to add.
   * @returns An Observable of the added secteur.
   */
  addSecteur(secteur: SecteurActivite): Observable<SecteurActivite> {
    return this.http.post<SecteurActivite>(`${API_SECTEUR_ACTIVITE.WRITE}${API_ENDPOINTS.AJOUTER}`, secteur).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Updates an existing secteur.
   * @param secteur - The secteur object to update.
   * @returns An Observable of the updated secteur.
   */
  updateSecteur(secteur: SecteurActivite): Observable<SecteurActivite> {
    return this.http.put<SecteurActivite>(`${API_SECTEUR_ACTIVITE.WRITE}${API_ENDPOINTS.MODIFIER}`, secteur).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Deletes a secteur by its ID.
   * @param id - The ID of the secteur to delete.
   * @returns An Observable of void.
   */
  deleteSecteurById(id: number): Observable<void> {
    return this.http.delete<void>(`${API_SECTEUR_ACTIVITE.DELETE}${API_ENDPOINTS.SUPPRIMER}/${id}`).pipe(
      catchError(this.handleError)
    );
  }
}
