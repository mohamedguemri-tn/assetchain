import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { environment } from '../../../environments/environment';
import { API_Investment } from '../../app.constants';

export interface Investment {
  id: number;
  name: string;
  amount: number;
  returns: number;
  status: string;
  description?: string;
  date: Date;
}

@Injectable({
  providedIn: 'root'
})
export class InvestmentService {

  private apiUrlRead = API_Investment.READ;
  private apiUrlWrite = API_Investment.WRITE;
  private apiUrlDelete = API_Investment.DELETE;

  constructor(private http: HttpClient) { }

  getInvestments(): Observable<Investment[]> {
    // Mock data for now - replace with actual API call
    return of([
      { id: 1, name: 'Tech Startup A', amount: 10000, returns: 1200, status: 'Active', date: new Date('2023-01-15') },
      { id: 2, name: 'Real Estate Fund', amount: 15000, returns: 1800, status: 'Active', date: new Date('2023-02-20') },
      { id: 3, name: 'SME Growth Fund', amount: 25000, returns: 2250, status: 'Active', date: new Date('2023-03-10') },
      { id: 4, name: 'Green Energy Project', amount: 5000, returns: 0, status: 'Pending', date: new Date('2023-04-05') }
    ]);
  }

  createInvestment(investment: Partial<Investment>): Observable<Investment> {
    return this.http.post<Investment>(this.apiUrlWrite, investment);
  }

  updateInvestment(id: number, investment: Partial<Investment>): Observable<Investment> {
    return this.http.put<Investment>(`${this.apiUrlWrite}/${id}`, investment);
  }

  deleteInvestment(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrlDelete}/${id}`);
  }
}
