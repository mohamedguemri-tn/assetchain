import { HttpClient } from '@angular/common/http';
import { EventEmitter, Injectable } from '@angular/core';
import { Observable, of, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_ENDPOINTS, API_Transactionactif } from '../../app.constants';
import { TransactionActif } from '../../models/transaction-actif.model';
import { Actif } from '../../models/actif.model';
import { Statut } from '../../models/statut.model';

@Injectable({
  providedIn: 'root',
})
export class PretService {
  public mockPrets: TransactionActif[] = [
    {
      id: 1,
      idActif: 1,
      dahTransaction: new Date(),
      montant: 7500,
      typeTransaction: 'DEMANDE_PRET',
      dahCreation: new Date(),
      utilsCreation: 'system',
      libTypeTransaction: 'Demande de prêt',
      description: JSON.stringify({
        taux: 7.5,
        duree: 12,
        garanties: [1],
        emetteur: '0x123...',
        statut: 'EN_ATTENTE',
        repaidAmount: 0,
        repayments: []
      }),
      actifNavigation: {
        id: 1,
        idPme: 1,
        idGarant: 1,
        idType: 1,
        nom: 'Actif 1',
        nbrUnite: 1,
        valUnitaire: 7500,
        statut: 'ACTIF',
        dahCreation: new Date(),
        utilsCreation: 'system',
        peutEtreVisualise: true,
        peutEtreModifie: true,
        peutEtreSupprime: true,
        libelleStatut: 'Actif'
      } as Actif,
      typeTransactionNavigation: {
        code: 'DEMANDE_PRET',
        libelle: 'Demande de prêt'
      } as Statut
    },
    {
      id:2,
      idActif: 2,
      dahTransaction: new Date(),
      montant: 3200,
      typeTransaction: 'PRET_ACTIF',
      dahCreation: new Date(),
      utilsCreation: 'system',
      libTypeTransaction: 'Prêt actif',
      description: JSON.stringify({
        taux: 6.8,
        duree: 12,
        garanties: [2],
        emetteur: '0x123...',
        statut: 'APPROUVE',
        repaidAmount: 0,
        repayments: []
      }),
      actifNavigation: {
        id: 2,
        idPme: 1,
        idGarant: 1,
        idType: 1,
        nom: 'Actif 2',
        nbrUnite: 1,
        valUnitaire: 3200,
        statut: 'ACTIF',
        dahCreation: new Date(),
        utilsCreation: 'system',
        peutEtreVisualise: true,
        peutEtreModifie: true,
        peutEtreSupprime: true,
        libelleStatut: 'Actif'
      } as Actif,
      typeTransactionNavigation: {
        code: 'PRET_ACTIF',
        libelle: 'Prêt actif'
      } as Statut
    },
    {
      id:3,
      idActif: 3,
      dahTransaction: new Date(),
      montant: 12000,
      typeTransaction: 'PRET_REJETE',
      dahCreation: new Date(),
      utilsCreation: 'system',
      libTypeTransaction: 'Prêt rejeté',
      description: JSON.stringify({
        taux: 8.2,
        duree: 12,
        garanties: [3],
        emetteur: '0x123...',
        statut: 'REJETE',
        repaidAmount: 0,
        repayments: []
      }),
      actifNavigation: {
        id: 3,
        idPme: 1,
        idGarant: 1,
        idType: 1,
        nom: 'Actif 3',
        nbrUnite: 1,
        valUnitaire: 12000,
        statut: 'ACTIF',
        dahCreation: new Date(),
        utilsCreation: 'system',
        peutEtreVisualise: true,
        peutEtreModifie: true,
        peutEtreSupprime: true,
        libelleStatut: 'Actif'
      } as Actif,
      typeTransactionNavigation: {
        code: 'PRET_REJETE',
        libelle: 'Prêt rejeté'
      } as Statut
    },
    {
      id:4,
      idActif: 4,
      dahTransaction: new Date(),
      montant: 15000,
      typeTransaction: 'PRET_REMBOURSE',
      dahCreation: new Date(),
      utilsCreation: 'system',
      libTypeTransaction: 'Prêt remboursé',
      description: JSON.stringify({
        taux: 7.0,
        duree: 12,
        garanties: [4],
        emetteur: '0x123...',
        statut: 'REMBOURSE',
        repaidAmount: 15000,
        repayments: [
          { amount: 3750, date: new Date('2023-06-30'), status: 'PAID', pretReference: 5123 },
          { amount: 3750, date: new Date('2023-07-30'), status: 'PAID', pretReference: 5123 },
          { amount: 3750, date: new Date('2023-08-30'), status: 'PAID', pretReference: 5123 },
          { amount: 3750, date: new Date('2023-09-30'), status: 'PAID', pretReference: 5123 }
        ]
      }),
      actifNavigation: {
        id: 4,
        idPme: 1,
        idGarant: 1,
        idType: 1,
        nom: 'Actif 4',
        nbrUnite: 1,
        valUnitaire: 15000,
        statut: 'ACTIF',
        dahCreation: new Date(),
        utilsCreation: 'system',
        peutEtreVisualise: true,
        peutEtreModifie: true,
        peutEtreSupprime: true,
        libelleStatut: 'Actif'
      } as Actif,
      typeTransactionNavigation: {
        code: 'PRET_REMBOURSE',
        libelle: 'Prêt remboursé'
      } as Statut
    }
  ];

  private apiUrlRead = API_Transactionactif.READ;
  private apiUrlWrite = API_Transactionactif.WRITE;
  private apiUrlDelete = API_Transactionactif.DELETE;

  constructor(private http: HttpClient) { }

  private handleError(error: any): Observable<never> {
    console.error('An error occurred:', error);
    return throwError(() => ({
      message: 'An error occurred. Please try again later.',
      details: error.message || error
    }));
  }

  getAllPrets(): Observable<TransactionActif[]> {
    return of(this.mockPrets);
  }

  createPret(pretData: {
    montant: number;
    dureeMois: number;
    taux: number;
    idActif?: number;
    garantiesIds: number[];
    emetteurWallet: string;
  }): Observable<TransactionActif> {
    const newPret: TransactionActif = {
      id: this.mockPrets.length + 1,
      idActif: pretData.idActif || 0,
      dahTransaction: new Date(),
      montant: pretData.montant,
      typeTransaction: 'DEMANDE_PRET',
      dahCreation: new Date(),
      utilsCreation: 'system',
      libTypeTransaction: 'Demande de prêt',
      description: JSON.stringify({
        taux: pretData.taux,
        duree: pretData.dureeMois,
        garanties: pretData.garantiesIds,
        emetteur: pretData.emetteurWallet,
        statut: 'EN_ATTENTE',
        repaidAmount: 0,
        repayments: []
      }),
      actifNavigation: {
        id: pretData.garantiesIds[0],
        idPme: 1,
        idGarant: 1,
        idType: 1,
        nom: `Actif ${pretData.garantiesIds[0]}`,
        nbrUnite: 1,
        valUnitaire: pretData.montant,
        statut: 'ACTIF',
        dahCreation: new Date(),
        utilsCreation: 'system',
        peutEtreVisualise: true,
        peutEtreModifie: true,
        peutEtreSupprime: true,
        libelleStatut: 'Actif'
      } as Actif,
      typeTransactionNavigation: {
        code: 'DEMANDE_PRET',
        libelle: 'Demande de prêt'
      } as Statut
    };

    this.mockPrets.push(newPret);
    return of(newPret);
  }

  pretStatusUpdated$ = new EventEmitter<number>();

  approvePret(transactionId: number, contractAddress: string): Observable<TransactionActif> {
    const pretIndex = this.mockPrets.findIndex(p => p.id === transactionId);
    if (pretIndex !== -1) {
      const pret = this.mockPrets[pretIndex];
      pret.typeTransaction = 'PRET_ACTIF';
      const details = JSON.parse(pret.description || '{}');
      details.statut = 'APPROUVE';
      details.contractAddress = contractAddress;
      details.dateApproval = new Date().toISOString();
      pret.description = JSON.stringify(details);
      pret.libTypeTransaction = 'Prêt actif';
      this.mockPrets[pretIndex] = pret;
      console.log(`Pret ${transactionId} updated to PRET_ACTIF/APPROUVE`);
      this.pretStatusUpdated$.emit(transactionId);
      return of(pret);
    }
    return throwError(() => new Error('Pret not found'));
  }

  createRemboursement(pretId: number, montant: number): Observable<TransactionActif> {
    const pret = this.mockPrets.find(p => p.id === pretId);
    if (!pret) {
      return throwError(() => new Error('Pret not found'));
    }

    const details = JSON.parse(pret.description || '{}');
    details.repaidAmount = (details.repaidAmount || 0) + montant;

    if (!details.repayments) details.repayments = [];
    details.repayments.push({
      amount: montant,
      date: new Date(),
      status: 'PAID',
      pretReference: pretId
    });
    pret.description = JSON.stringify(details);

    if (details.repaidAmount >= pret.montant) {
      pret.typeTransaction = 'PRET_REMBOURSE';
      pret.libTypeTransaction = 'Prêt remboursé';
    }

    this.pretStatusUpdated$.emit(pretId);
    console.log(`Emitting pretStatusUpdated$ for pret ${pretId}`);
    return of(pret);
  }

  deletePret(transactionId: number): Observable<void> {
    const index = this.mockPrets.findIndex(p => p.id === transactionId);
    if (index === -1) {
      return throwError(() => new Error('Pret not found'));
    }

    this.mockPrets.splice(index, 1);
    return of(void 0);
  }

  getPretById(id: number): Observable<TransactionActif> {
    const pret = this.mockPrets.find(p => p.id === id);
    if (pret) {
      return of(pret);
    } else {
      return throwError(() => new Error('Pret not found'));
    }
  }
}
