import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_Paramblckchain, API_ENDPOINTS } from '../../app.constants';
import { ParamBlockchain } from '../../models/parm-blockchain.model';

@Injectable({
  providedIn: 'root',
})
export class ParamBlockchainService {
  private apiUrlRead = API_Paramblckchain.READ;
  private apiUrlWrite = API_Paramblckchain.WRITE;
  private apiUrlDelete = API_Paramblckchain.DELETE;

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
   * Gets all ParamBlockchain.
   * @returns An Observable of the list of ParamBlockchain.
   */
  getAllParamBlockchain(): Observable<ParamBlockchain[]> {
    return this.http.get<any>(`${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_TOUS}`).pipe(
      map((response) => response.$values || []),
      catchError(this.handleError)
    );
  }

  /**
   * Adds a new ParamBlockchain.
   * @param paramBlockchain - The ParamBlockchain object to add.
   * @returns An Observable of the added ParamBlockchain.
   */
  addParamBlockchain(paramBlockchain: ParamBlockchain): Observable<ParamBlockchain> {
    return this.http.post<ParamBlockchain>(`${this.apiUrlWrite}${API_ENDPOINTS.AJOUTER}`, paramBlockchain).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Updates an existing ParamBlockchain.
   * @param paramBlockchain - The ParamBlockchain object to update.
   * @returns An Observable of the updated ParamBlockchain.
   */
  updateParamBlockchain(paramBlockchain: ParamBlockchain): Observable<ParamBlockchain> {
    return this.http.put<ParamBlockchain>(`${this.apiUrlWrite}${API_ENDPOINTS.MODIFIER}`, paramBlockchain).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Deletes a ParamBlockchain by its ID.
   * @param id - The ID of the ParamBlockchain to delete.
   * @returns An Observable of void.
   */
  deleteParamBlockchainById(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrlDelete}${API_ENDPOINTS.SUPPRIMER}/${id}`).pipe(
      catchError(this.handleError)
    );
  }
}
