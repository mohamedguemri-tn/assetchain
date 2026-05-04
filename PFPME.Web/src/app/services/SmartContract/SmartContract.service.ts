import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SmartContract } from '../../models/smartcontract.model';

@Injectable({
  providedIn: 'root'
})
export class SmartContractService {
  private apiUrl = `${environment}/smart-contracts`;

  constructor(private http: HttpClient) { }

  createSmartContract(contract: Partial<SmartContract>): Observable<SmartContract> {
    return this.http.post<SmartContract>(this.apiUrl, contract);
  }

  getSmartContractById(id: number): Observable<SmartContract> {
    return this.http.get<SmartContract>(`${this.apiUrl}/${id}`);
  }

  updateSmartContract(id: number, updates: Partial<SmartContract>): Observable<SmartContract> {
    return this.http.put<SmartContract>(`${this.apiUrl}/${id}`, updates);
  }
}
