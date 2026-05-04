import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, of, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_ENDPOINTS, API_Justificatif } from '../../../app.constants';
@Injectable({
  providedIn: 'root'
})
export class JustificatifService {

  private apiUrlRead = API_Justificatif.READ;
  private apiUrlWrite = API_Justificatif.WRITE;
  private apiUrlDelete = API_Justificatif.DELETE;

  constructor(private http: HttpClient) { }

    private handleError(error: HttpErrorResponse): Observable<never> {
    console.error('Error details:', {
      status: error.status,
      message: error.message,
      url: error.url,
      error: error.error, // Ceci contient souvent le message détaillé du serveur
    });

    let errorMessage = 'Une erreur est survenue';
    if (error.error?.title) {
      errorMessage = error.error.title;
    } else if (error.error) {
      errorMessage =
        typeof error.error === 'string'
          ? error.error
          : JSON.stringify(error.error);
    }

    return throwError(() => ({
      message: errorMessage,
      details: error.message,
      status: error.status,
      serverError: error.error,
    }));
  }

    /**
     * Gets a Justificatif by its ID.
     * @param id - The ID of the Justificatif to retrieve.
     * @returns An Observable of the Justificatif.
     */
    getJustificatif(id: number): Observable<any> {
      const url = `${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_PAR_ID}/${id}`;
      return this.http.get<any>(url).pipe(catchError(this.handleError));
    }

      getAllJustificatifpme(idPme: number): Observable<any[]> {
        const url = `${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_PAR_ID}-pme/${idPme}`;
        return this.http.get<any>(url).pipe(
          map((response) => response.$values || []),
          catchError(this.handleError)
        );
      }

      getAllJustificatifUser(idUser: string): Observable<any[]> {
        const url = `${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_PAR_ID}-user/${idUser}`;
        return this.http.get<any>(url).pipe(
          map((response) => response.$values || []),
          catchError(this.handleError)
        );
      }

      viewJustificatif(id: number): Observable<any> {
        const url = `${this.apiUrlRead}${API_ENDPOINTS.VIEW}/${id}`;
        return this.http.get<any>(url, { responseType: 'blob' as 'json' }).pipe(
          catchError(this.handleError)
        );
      }

downloadJustificatif(id: number): Observable<Blob> {
  const url = `${this.apiUrlRead}${API_ENDPOINTS.DOWNLOAD}/${id}`;
  return this.http.get(url, { responseType: 'blob' }).pipe(
    catchError(this.handleError)
  );
}




}