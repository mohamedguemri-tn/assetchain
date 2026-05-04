import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, of, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { Actif } from '../../models/actif.model';
import { API_Actif, API_ENDPOINTS } from '../../app.constants';

@Injectable({
  providedIn: 'root',
})
export class ActifService {
  updateActifTokenization(id: number, tokenId: any, txHash: any) {
    throw new Error('Method not implemented.');
  }

  private apiUrlRead = API_Actif.READ;
  private apiUrlWrite = API_Actif.WRITE;
  private apiUrlDelete = API_Actif.DELETE;

  constructor(private http: HttpClient) { }

  /**
   * Handles HTTP errors and returns a user-friendly error message.
   * @param error - The error object.
   * @returns An Observable that emits an error.
   */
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
   * Adds a new Actif.
   * @param actif - The Actif object to add.
   * @returns An Observable of the added Actif.
   */
  addActif(actif: Actif): Observable<Actif> {
    const url = `${this.apiUrlWrite}${API_ENDPOINTS.AJOUTER}`;
    return this.http.post<Actif>(url, actif).pipe(catchError(this.handleError));
  }

  /**
   * Updates an existing Actif.
   * @param actif - The Actif object to update.
   * @returns An Observable of the updated Actif.
   */
  updateActif(actif: Actif): Observable<Actif> {
    const url = `${this.apiUrlWrite}${API_ENDPOINTS.MODIFIER}`;
    return this.http.put<Actif>(url, actif).pipe(catchError(this.handleError));
  }

 
  
  /**
   * Updates a list of Actifs.
   * @param actifs - The list of Actifs to update.
   * @returns An Observable of the updated Actifs.
   */
  updateListeActifs(actifs: Actif[]): Observable<Actif[]> {
    const url = `${this.apiUrlWrite}${API_ENDPOINTS.MODIFIER}-list`;
    return this.http
      .put<Actif[]>(url, actifs)
      .pipe(catchError(this.handleError));
  }

  /**
   * Gets an Actif by its ID.
   * @param id - The ID of the Actif to retrieve.
   * @returns An Observable of the Actif.
   */
  getActif(id: number): Observable<Actif> {
    const url = `${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_PAR_ID}/${id}`;
    return this.http.get<Actif>(url).pipe(catchError(this.handleError));
  }
  /**
  * Deletes an Actif by its ID.
  * @param id - The ID of the Actif to delete.
  * @returns An Observable of void.
  */
  deleteActif(id: number): Observable<void> {
    const url = `${this.apiUrlDelete}${API_ENDPOINTS.SUPPRIMER}/${id}`;
    return this.http.delete<void>(url).pipe(
      catchError(this.handleError)
    );
  }

  /**
   * Gets all Actifs.
   * @returns An Observable of the list of Actifs.
   */
  getAllActif(): Observable<Actif[]> {
    const url = `${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_TOUS}`;
    return this.http.get<any>(url).pipe(
      map((response) => response.$values || []),
      catchError(this.handleError)
    );
  }


  getAllActifpme(idPme: number): Observable<Actif[]> {
    const url = `${this.apiUrlRead}${API_ENDPOINTS.OBTENIR_TOUS}-pme/${idPme}`;
    return this.http.get<any>(url).pipe(
      map((response) => response.$values || []),
      catchError(this.handleError)
    );
  }

    //  return of([
    //    {
    //      id: 1,
    //      idPme: 1,
    //      idGarant: 2,
    //      idType: 1,
    //      idSmartContract: undefined,
    //      nom: 'Immeuble Commercial',
    //      description: 'Bâtiment de bureaux situé en centre-ville',
    //      datAcquisition: new Date('2020-01-15'),
    //      nbrUnite: 1,
    //      valUnitaire: 50,
    //      localisation: 'Tunis',
    //      statut: 'DISPONIBLE',
    //      dahCreation: new Date(),
    //      utilsCreation: 'Admin',
    //      peutEtreVisualise: true,
    //      peutEtreModifie: true,
    //      peutEtreSupprime: true,
    //      libelleStatut: 'Disponible',
    //    },
    //    {
    //      id: 2,
    //      idPme: 1,
    //      idGarant: 3,
    //      idType: 2,
    //      idSmartContract: undefined,
    //      nom: 'Véhicule de Livraison',
    //      description: 'Camionnette pour livraisons',
    //      datAcquisition: new Date('2021-03-20'),
    //      nbrUnite: 1,
    //      valUnitaire: 25,
    //      localisation: 'Sousse',
    //      statut: 'EN_UTILISATION',
    //      dahCreation: new Date(),
    //      utilsCreation: 'Admin',
    //      peutEtreVisualise: true,
    //      peutEtreModifie: true,
    //      peutEtreSupprime: true,
    //      libelleStatut: 'En utilisation',
    //    },
    //    {
    //      id: 3,
    //      idPme: 2,
    //      idGarant: 1,
    //      idType: 3,
    //      idSmartContract: 4,
    //      nom: 'Machine de Production',
    //      description: 'Machine industrielle pour la production',
    //      datAcquisition: new Date('2019-11-10'),
    //      nbrUnite: 1,
    //      valUnitaire: 150,
    //      localisation: 'Sfax',
    //      statut: 'ATO',
    //      dahCreation: new Date(),
    //      utilsCreation: 'Admin',
    //      peutEtreVisualise: true,
    //      peutEtreModifie: true,
    //      peutEtreSupprime: true,
    //      libelleStatut: 'Tokenisé',
    //    },
    //  ]);
    //}

    ///**
    // * Gets all Actifs for a specific Garant.
    // * @param idGarant - The ID of the Garant.
    // * @returns An Observable of the list of Actifs.
    // */
    //getActifsGarant(idGarant: number): Observable<Actif[]> {
    //  const url = `${this.apiUrlRead}/obtenir-tous-garant/${idGarant}`;
    //  return this.http.get<Actif[]>(url).pipe(catchError(this.handleError));
    //}

    ///**
    // * Gets all Actifs for a specific PME.
    // * @param idPme - The ID of the PME.
    // * @returns An Observable of the list of Actifs.
    // */
    //obtenirTousActifsPme(idPme: number): Observable<Actif[]> {
    //  const url = `${this.apiUrlRead}/obtenir-tous-pme/${idPme}`;
    //  return this.http.get<Actif[]>(url).pipe(catchError(this.handleError));
    //}

    ///**
    // * Deletes an Actif by its ID.
    // * @param id - The ID of the Actif to delete.
    // * @returns An Observable of void.
    // */
    //deleteActif(id: number): Observable<void> {
    //  const url = `${this.apiUrlDelete}${API_ENDPOINTS.SUPPRIMER}/${id}`;
    //  return this.http.delete<void>(url).pipe(catchError(this.handleError));
    //}

    ///**
    // * Deletes all Actifs for a specific PME.
    // * @param idPme - The ID of the PME.
    // * @returns An Observable of void.
    // */
    //deleteActifsPme(idPme: number): Observable<void> {
    //  const url = `${this.apiUrlDelete}/supprimer-pme/${idPme}`;
    //  return this.http.delete<void>(url).pipe(catchError(this.handleError));
    //}

    ///**
    // * Deletes all Actifs for a specific Garant.
    // * @param idGarant - The ID of the Garant.
    // * @returns An Observable of void.
    // */
    //deleteActifsGarant(idGarant: number): Observable<void> {
    //  const url = `${this.apiUrlDelete}/supprimer-garant/${idGarant}`;
    //  return this.http.delete<void>(url).pipe(catchError(this.handleError));
    //}
  }

