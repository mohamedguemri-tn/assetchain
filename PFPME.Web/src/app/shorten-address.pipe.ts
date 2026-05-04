import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortenAddress',
   standalone: true
})
export class ShortenAddressPipe implements PipeTransform {
  transform(address: string, length: number = 4): string {
    if (!address) return '';
    return `${address.slice(0, length + 2)}...${address.slice(-length)}`;
  }
}
