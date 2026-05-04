import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs/operators';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class CurrencyService {
  constructor(private http: HttpClient) {}

  convertUsdToEth(usdAmount: number): Observable<number> {
    const apiUrl =
      'https://api.coingecko.com/api/v3/simple/price?ids=ethereum&vs_currencies=usd';

    return this.http.get<any>(apiUrl).pipe(
      map(response => {
        const ethPriceInUsd = response.ethereum.usd;
        return usdAmount / ethPriceInUsd;
      })
    );
  }
}
