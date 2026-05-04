import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError, of, forkJoin, Observer, ObservableLike } from 'rxjs';
import { catchError, map, switchMap } from 'rxjs/operators';
import { API_Proprietaire, API_ENDPOINTS } from '../../app.constants';
import { Proprietaire } from '../../models/proprietaire.model';
import { environment } from '../../../environments/environment';


@Injectable({
  providedIn: 'root',
})
export class ProprietaireService {
  private apiUrlRead = API_Proprietaire.READ;
  private apiUrlWrite = API_Proprietaire.WRITE;
  private apiUrlDelete = API_Proprietaire.DELETE;

  private apiRejection = environment.deleteApiUrl + '/Approval';
  private apiApproval = environment.postApiUrl + '/Approval';
  private apiEmail = environment.postApiUrl + '/IdentityUser';
  constructor(private http: HttpClient) { }

  private handleError(error: any): Observable<never> {
    console.error('An error occurred:', error);
    return throwError(() => ({
      message: 'An error occurred. Please try again later.',
      details: error.message || error,
    }));
  }

  approve(proprietaireId: string): Observable<void> {
    return this.http.post<void>(`${this.apiApproval}/approve/pme/${proprietaireId}`, {}).pipe(
      catchError(this.handleError)
    );
  }

/*reject(proprietaireId: string, reason: string, utilsCreation:string,courriel: string): Observable<void> {
  const body = { reason };
  this.http.post<void>(`${this.apiEmail}/reject-pme/${utilsCreation}`, reason);
  this.http.post<void>(`${this.apiEmail}/reject-pme/${courriel}`, reason);

  return 
}*/

reject(proprietaireId: string, reason: string, utilsCreation: string, courriel: string): Observable<void> {
  const encodedUtils = encodeURIComponent(utilsCreation);
  const encodedCourriel = encodeURIComponent(courriel);

  // Send the raw string in quotes to match the API expectation
  const body = `"${reason}"`;

  return forkJoin([
    this.http.post<void>(`${this.apiEmail}/reject-pme/${encodedUtils}`, body, {
      headers: { 'Content-Type': 'application/json' }
    }),
    this.http.post<void>(`${this.apiEmail}/reject-pme/${encodedCourriel}`, body, {
      headers: { 'Content-Type': 'application/json' }
    }),

    
  ]).pipe(
  switchMap(() => 
    this.http.delete<void>(`${this.apiRejection}/reject/pmes/${proprietaireId}`)
  ),
  catchError(this.handleError)
);
}




  getPendingPmes(): Observable<Proprietaire[]> {
    return this.http.get<any>(`${this.apiUrlRead}/obtenir-non-approves`).pipe(
      map((response) => response.$values || []),
      catchError(this.handleError)
    );
  }

  getAllProprietaires(): Observable<Proprietaire[]> {
    return this.http.get<any>(`${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_TOUS}`).pipe(
      map((response) => response.$values || []),
      catchError(this.handleError)
    );
  }

  getAllProprietairesPME(): Observable<Proprietaire[]> {
    return this.http.get<any>(`${this.apiUrlRead}/obtenir-pmes`).pipe(
      map((response) => response.$values || []),
      catchError(this.handleError)
    );
  }
 


  getAllProprietairesGarants(): Observable<Proprietaire[]> {
    return this.http.get<any>(`${this.apiUrlRead}/obtenir-garants`).pipe(
      map((response) => response.$values || []),
      catchError(this.handleError)
    );
  }


  getProprietaireById(id: number): Observable<Proprietaire> {
    return this.http.get<Proprietaire>(`${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_PAR_ID}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  addProprietaire(proprietaire: Proprietaire): Observable<Proprietaire> {
    return this.http.post<Proprietaire>(`${this.apiUrlWrite}${API_ENDPOINTS.AJOUTER}`, proprietaire).pipe(
      catchError(this.handleError)
    );
  }

updateProprietaire(proprietaire: Proprietaire, courriel: string, email: string): Observable<Proprietaire> {
  const encodedCourriel = encodeURIComponent(courriel);
  const encodedEmail = encodeURIComponent(email);

  return forkJoin([
    this.http.post<void>(`${this.apiEmail}/approve-pme/${encodedCourriel}`, {}, {
      headers: { 'Content-Type': 'application/json' }
    }),
    this.http.post<void>(`${this.apiEmail}/approve-pme/${encodedEmail}`, {}, {
      headers: { 'Content-Type': 'application/json' }
    }),
  ]).pipe(
    switchMap(() =>
      this.http.put<Proprietaire>(`${this.apiUrlWrite}${API_ENDPOINTS.MODIFIER}`, proprietaire)
    ),
    catchError(this.handleError)
  );
}

  deleteProprietaireById(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrlDelete}${API_ENDPOINTS.SUPPRIMER}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  checkByNumFiscal(numFiscal: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrlRead}/${API_ENDPOINTS.OBTENIR_PAR_NUM_FISCAL}/${numFiscal}`).pipe(
      catchError(this.handleError)
    )
  }
} 
