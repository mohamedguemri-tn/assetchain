import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-status-badge',
  standalone: true,
  imports: [CommonModule],
  template: `
    <span [class]="getBadgeClass()" class="badge gap-1.5 shadow-sm border border-black/5">
      <span class="h-1.5 w-1.5 rounded-full animate-pulse" [class]="getDotClass()"></span>
      {{ label }}
    </span>
  `
})
export class StatusBadgeComponent {
  @Input() status = '';
  @Input() label = '';

  getBadgeClass(): string {
    const s = this.status.toUpperCase();
    if (['ATO', 'TOKENISÉ', 'ACCEPTED', 'PAID', 'APPROVED', 'ACTIVE', 'SUCCESS'].includes(s)) return 'badge-success';
    if (['REFUSED', 'REJECTED', 'CLOSED', 'DANGER', 'ERROR'].includes(s)) return 'badge-danger';
    if (['PENDING', 'EN ATTENTE', 'WARNING'].includes(s)) return 'badge-warning';
    if (['INFO', 'DIS', 'DISPONIBLE'].includes(s)) return 'badge-info';
    return 'badge-slate';
  }

  getDotClass(): string {
    const s = this.status.toUpperCase();
    if (['ATO', 'TOKENISÉ', 'ACCEPTED', 'PAID', 'APPROVED', 'ACTIVE', 'SUCCESS'].includes(s)) return 'bg-success';
    if (['REFUSED', 'REJECTED', 'CLOSED', 'DANGER', 'ERROR'].includes(s)) return 'bg-danger';
    if (['PENDING', 'EN ATTENTE', 'WARNING'].includes(s)) return 'bg-warning';
    if (['INFO', 'DIS', 'DISPONIBLE'].includes(s)) return 'bg-info';
    return 'bg-slate-400';
  }
}
