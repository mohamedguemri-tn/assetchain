import { Injectable } from '@angular/core';
import { Observable, of, throwError } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { PretService } from '../pret/transactif.service';
import { TransactionActif } from '../../models/transaction-actif.model';

export interface Loan {
  id: string;
  borrower: {
    id: string;
    name: string;
    type: string;
    avatar: string;
  };
  amount: number;
  interestRate: number;
  dueDate: Date;
  status: 'PENDING' | 'ACCEPTED' | 'REFUSED' | 'CLOSED';
  description?: string;
  repayments?: {
    amount: number;
    date: Date;
    status: 'PENDING' | 'PAID';
    isWithdrawn?: boolean;
  }[];
}

@Injectable({
  providedIn: 'root'
})
export class LoanService {
  private mockLoans: Loan[] = [
    {
      id: 'LN-1',
      borrower: {
        id: 'B-1',
        name: 'Actif 1',
        type: 'MA_PME',
        avatar: 'https://ui-avatars.com/api/?name=Ma+PME'
      },
      amount: 7500,
      interestRate: 7.5,
      dueDate: new Date(),
      status: 'PENDING',
      description: 'Prêt pour expansion commerciale',
      repayments: []
    },
    {
      id: 'LN-2',
      borrower: {
        id: 'B-2',
        name: 'Actif 2',
        type: 'MA_PME',
        avatar: 'https://ui-avatars.com/api/?name=Ma+PME'
      },
      amount: 3200,
      interestRate: 6.8,
      dueDate: new Date(),
      status: 'ACCEPTED',
      description: 'Prêt pour équipement professionnel',
      repayments: [
        { amount: 800, date: new Date('2025-08-01'), status: 'PAID', isWithdrawn: false },
        { amount: 800, date: new Date('2025-09-01'), status: 'PENDING', isWithdrawn: false },
        { amount: 800, date: new Date('2025-10-01'), status: 'PENDING', isWithdrawn: false },
        { amount: 800, date: new Date('2025-11-01'), status: 'PENDING', isWithdrawn: false }
      ]
    },
    {
      id: 'LN-3',
      borrower: {
        id: 'B-3',
        name: 'Actif 3',
        type: 'MA_PME',
        avatar: 'https://ui-avatars.com/api/?name=Ma+PME'
      },
      amount: 12000,
      interestRate: 8.2,
      dueDate: new Date(),
      status: 'REFUSED',
      description: 'Prêt pour développement logiciel',
      repayments: []
    },
    {
      id: 'LN-4',
      borrower: {
        id: 'B-4',
        name: 'Actif 4',
        type: 'MA_PME',
        avatar: 'https://ui-avatars.com/api/?name=Ma+PME'
      },
      amount: 15000,
      interestRate: 7.0,
      dueDate: new Date(),
      status: 'CLOSED',
      description: 'Prêt pour installation panneaux solaires',
      repayments: [
        { amount: 3750, date: new Date('2025-05-30'), status: 'PAID', isWithdrawn: true },
        { amount: 3750, date: new Date('2025-07-30'), status: 'PAID', isWithdrawn: true },
        { amount: 3750, date: new Date('2025-08-30'), status: 'PAID', isWithdrawn: true },
        { amount: 3750, date: new Date('2025-09-30'), status: 'PAID', isWithdrawn: true }
      ]
    }
  ];

  constructor(private pretService: PretService) { }

  getLoans(): Observable<Loan[]> {
    return of(this.mockLoans);
  }

  getLoanById(id: string): Observable<Loan | undefined> {
    return of(this.mockLoans.find(loan => loan.id === id));
  }

  updateLoanStatus(id: string, status: Loan['status']): Observable<Loan> {
    const loan = this.mockLoans.find(l => l.id === id);
    if (!loan) {
      return throwError(() => new Error('Loan not found'));
    }
    loan.status = status;
    return of(loan);
  }

  updateLoan(loan: Loan): Observable<Loan> {
    const index = this.mockLoans.findIndex(l => l.id === loan.id);
    if (index === -1) {
      return throwError(() => new Error('Loan not found'));
    }
    this.mockLoans[index] = { ...loan };
    return of(this.mockLoans[index]);
  }

  reopenLoan(id: string): Observable<Loan> {
    const loan = this.mockLoans.find(l => l.id === id);
    if (!loan) {
      return throwError(() => new Error('Loan not found'));
    }
    loan.status = 'PENDING';
    return of(loan);
  }

  closeLoan(id: string): Observable<Loan> {
    const loan = this.mockLoans.find(l => l.id === id);
    if (!loan) {
      return throwError(() => new Error('Loan not found'));
    }
    loan.status = 'CLOSED';
    return of(loan);
  }

  addLoan(loan: Loan): Observable<Loan> {
    const newLoan = { ...loan, id: loan.id || `LN-${Date.now()}` };
    this.mockLoans.push(newLoan);
    return of(newLoan);
  }

  syncWithPret(pretId: number): Observable<Loan> {
    const loanId = `LN-${pretId}`;
    const loan = this.mockLoans.find(l => l.id === loanId);
    if (!loan) {
      return throwError(() => new Error('Loan not found'));
    }
    return of(loan);
  }

  getPretIdFromLoanId(loanId: string): Observable<number> {
    const numericIdMatch = loanId.match(/LN-(\d+)/);
    if (!numericIdMatch) {
      console.error(`Invalid loan ID format: ${loanId}`);
      return throwError(() => new Error('Invalid loan ID format'));
    }
    const numericId = parseInt(numericIdMatch[1], 10);
    if (isNaN(numericId)) {
      console.error(`Invalid numeric ID in loan ID: ${loanId}`);
      return throwError(() => new Error('Invalid loan ID format'));
    }
    return this.pretService.getPretById(numericId).pipe(
      map(pret => {
        console.log(`Found pret for loan ID ${loanId}:`, pret);
        return pret.id;
      }),
      catchError(error => {
        console.error(`No pret found for loan ID ${loanId}:`, error);
        return throwError(() => new Error(`Pret not found for loan ID ${loanId}`));
      })
    );
  }
}
