import { Injectable } from '@angular/core';
import { Observable, of, throwError } from 'rxjs';
import { TransactionActif } from '../../models/transaction-actif.model';
import { Actif } from '../../models/actif.model';
import { Statut } from '../../models/statut.model';

@Injectable({
  providedIn: 'root'
})
export class TransactionActifService {
  private mockTransactionActifs: TransactionActif[] = [
    {
      id: 1,
      idActif: 1,
      dahTransaction: new Date(),
      montant: 10000,
      typeTransaction: 'ACTIF',
      dahCreation: new Date(),
      utilsCreation: 'system',
      libTypeTransaction: 'Actif 1',
      description: JSON.stringify({
        type: 'Immobilier',
        localisation: 'Paris',
        surface: '100m²'
      }),
      actifNavigation: {
        id: 1,
        idPme: 1,
        idGarant: 1,
        idType: 1,
        nom: 'Appartement Paris',
        nbrUnite: 1,
        valUnitaire: 10000,
        statut: 'ACTIF',
        dahCreation: new Date(),
        utilsCreation: 'system',
        peutEtreVisualise: true,
        peutEtreModifie: true,
        peutEtreSupprime: true,
        libelleStatut: 'Actif'
      } as Actif,
      typeTransactionNavigation: {
        code: 'ACTIF',
        libelle: 'Actif'
      } as Statut
    },
    {
      id: 2,
      idActif: 2,
      dahTransaction: new Date(),
      montant: 20000,
      typeTransaction: 'ACTIF',
      dahCreation: new Date(),
      utilsCreation: 'system',
      libTypeTransaction: 'Actif 2',
      description: JSON.stringify({
        type: 'Equipement',
        marque: 'Caterpillar',
        modele: 'CAT-320'
      }),
      actifNavigation: {
        id: 2,
        idPme: 1,
        idGarant: 1,
        idType: 2,
        nom: 'Pelle Mécanique',
        nbrUnite: 1,
        valUnitaire: 20000,
        statut: 'ACTIF',
        dahCreation: new Date(),
        utilsCreation: 'system',
        peutEtreVisualise: true,
        peutEtreModifie: true,
        peutEtreSupprime: true,
        libelleStatut: 'Actif'
      } as Actif,
      typeTransactionNavigation: {
        code: 'ACTIF',
        libelle: 'Actif'
      } as Statut
    },
    {
      id: 3,
      idActif: 3,
      dahTransaction: new Date(),
      montant: 30000,
      typeTransaction: 'ACTIF',
      dahCreation: new Date(),
      utilsCreation: 'system',
      libTypeTransaction: 'Actif 3',
      description: JSON.stringify({
        type: 'Véhicule',
        marque: 'Mercedes',
        modele: 'Sprinter'
      }),
      actifNavigation: {
        id: 3,
        idPme: 1,
        idGarant: 1,
        idType: 3,
        nom: 'Camion de Livraison',
        nbrUnite: 1,
        valUnitaire: 30000,
        statut: 'ACTIF',
        dahCreation: new Date(),
        utilsCreation: 'system',
        peutEtreVisualise: true,
        peutEtreModifie: true,
        peutEtreSupprime: true,
        libelleStatut: 'Actif'
      } as Actif,
      typeTransactionNavigation: {
        code: 'ACTIF',
        libelle: 'Actif'
      } as Statut
    }
  ];

  getAllTransactionActifs(): Observable<TransactionActif[]> {
    return of(this.mockTransactionActifs);
  }

  getTransactionActifById(id: number): Observable<TransactionActif | undefined> {
    const actif = this.mockTransactionActifs.find(ta => ta.id === id);
    if (actif) {
      return of(actif);
    } else {
      return throwError(() => new Error('Transaction Actif not found'));
    }
  }

  createTransactionActif(actifData: Partial<TransactionActif>): Observable<TransactionActif> {
    const newActif: TransactionActif = {
      id: this.mockTransactionActifs.length + 1,
      idActif: actifData.idActif || 0,
      dahTransaction: new Date(),
      montant: actifData.montant || 0,
      typeTransaction: 'ACTIF',
      dahCreation: new Date(),
      utilsCreation: 'system',
      libTypeTransaction: `Actif ${this.mockTransactionActifs.length + 1}`,
      description: actifData.description || '',
      actifNavigation: {
        id: this.mockTransactionActifs.length + 1,
        idPme: 1,
        idGarant: 1,
        idType: 1,
        nom: `Actif ${this.mockTransactionActifs.length + 1}`,
        nbrUnite: 1,
        valUnitaire: actifData.montant || 0,
        statut: 'ACTIF',
        dahCreation: new Date(),
        utilsCreation: 'system',
        peutEtreVisualise: true,
        peutEtreModifie: true,
        peutEtreSupprime: true,
        libelleStatut: 'Actif'
      } as Actif,
      typeTransactionNavigation: {
        code: 'ACTIF',
        libelle: 'Actif'
      } as Statut
    };

    this.mockTransactionActifs.push(newActif);
    return of(newActif);
  }

  updateTransactionActif(id: number, actifData: Partial<TransactionActif>): Observable<TransactionActif> {
    const index = this.mockTransactionActifs.findIndex(ta => ta.id === id);
    if (index === -1) {
      return throwError(() => new Error('Transaction Actif not found'));
    }

    const updatedActif = { ...this.mockTransactionActifs[index], ...actifData };
    this.mockTransactionActifs[index] = updatedActif;
    return of(updatedActif);
  }

  deleteTransactionActif(id: number): Observable<void> {
    const index = this.mockTransactionActifs.findIndex(ta => ta.id === id);
    if (index === -1) {
      return throwError(() => new Error('Transaction Actif not found'));
    }

    this.mockTransactionActifs.splice(index, 1);
    return of(void 0);
  }
}
