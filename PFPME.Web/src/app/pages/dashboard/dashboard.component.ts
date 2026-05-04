//import { Component } from '@angular/core';
//import { CommonModule } from '@angular/common';
//import { AuthService } from '../../services/auth.service';

//@Component({
//  selector: 'app-dashboard',
//  standalone: true,
//  imports: [
//    CommonModule,
   
 
//  ],
//  template: `
//    <ng-container [ngSwitch]="userRole">
//      <app-pme-dashboard *ngSwitchCase="'PME'"></app-pme-dashboard>
//      <app-investor-dashboard *ngSwitchCase="'INVESTOR'"></app-investor-dashboard>
//      <app-garant-dashboard *ngSwitchCase="'GARANT'"></app-garant-dashboard>
//      <div *ngSwitchDefault class="error-container">
//        <h2>Access Denied</h2>
//        <p>You don't have permission to access this dashboard.</p>
//      </div>
//    </ng-container>
//  `,
//  styles: [`
//    .error-container {
//      padding: 2rem;
//      text-align: center;
//      color: var(--danger);
//    }
//  `]
//})
//export class DashboardComponent {
//  userRole: string;

//  constructor(private authService: AuthService) {
//    this.userRole = this.authService.getCurrentUser()?.role || '';
//  }
//}
