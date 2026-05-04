import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'formatNumber',
  standalone: true
})
export class FormatNumberPipe implements PipeTransform {
  transform(value: number | string | null | undefined): string {
    if (value === null || value === undefined) return '0';

    const numValue = typeof value === 'string' ? parseFloat(value) : value;

    if (isNaN(numValue)) return '0';

    const absValue = Math.abs(numValue);

    const suffixes = [
      { value: 1e33, symbol: 'D' }, // Décillion
      { value: 1e30, symbol: 'N' }, // Nonillion
      { value: 1e27, symbol: 'O' }, // Octillion
      { value: 1e24, symbol: 'S' }, // Septillion
      { value: 1e21, symbol: 'Sx' }, // Sextillion
      { value: 1e18, symbol: 'Qi' }, // Quintillion
      { value: 1e15, symbol: 'Q' }, // Quadrillion
      { value: 1e12, symbol: 'T' }, // Trillion
      { value: 1e9, symbol: 'B' },  // Billion
      { value: 1e6, symbol: 'M' },  // Million
      { value: 1e3, symbol: 'K' }   // Thousand
    ];

    for (const suffix of suffixes) {
      if (absValue >= suffix.value) {
        return (numValue / suffix.value).toFixed(1).replace(/\.0$/, '') + ' ' + suffix.symbol;
      }
    }

    return numValue.toString();
  }
}
