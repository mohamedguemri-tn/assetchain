import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { SidebarComponent } from './sidebar/sidebar.component';
import { NavbarComponent } from './navbar/navbar.component';
import { WalletService } from '../../services/wallet/wallet.service';

@Component({
  selector: 'app-dashboard-layout',
  standalone: true,
  imports: [CommonModule, RouterModule, SidebarComponent, NavbarComponent],
  template: `
    <div class="flex h-screen bg-slate-50 overflow-hidden">
      <!-- Sidebar -->
      <app-sidebar></app-sidebar>

      <!-- Main Container -->
      <div class="flex-1 flex flex-col min-w-0 overflow-hidden">
        <!-- Navbar -->
        <app-navbar 
          [pageTitle]="pageTitle" 
          [address]="connectedAddress"
          (onConnect)="connectWallet()">
        </app-navbar>

        <!-- Content Area -->
        <main class="flex-1 relative overflow-y-auto focus:outline-none custom-scrollbar">
          <div class="py-6 md:py-8 px-4 md:px-8 max-w-7xl mx-auto">
            <router-outlet></router-outlet>
          </div>
        </main>
      </div>
    </div>
  `,
  styles: [`
    .custom-scrollbar::-webkit-scrollbar { width: 6px; }
    .custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
    .custom-scrollbar::-webkit-scrollbar-thumb { background: #e2e8f0; border-radius: 10px; }
    .custom-scrollbar::-webkit-scrollbar-thumb:hover { background: #cbd5e1; }
  `]
})
export class DashboardLayoutComponent implements OnInit {
  @Input() pageTitle = 'Dashboard';
  connectedAddress: string | null = null;

  constructor(private walletService: WalletService) {}

  ngOnInit() {
    this.checkConnection();
  }

  async checkConnection() {
    // Check if wallet is already connected
    // This is a placeholder, implementation depends on wallet service
  }

  async connectWallet() {
    try {
      this.connectedAddress = await this.walletService.connectWallet();
    } catch (error) {
      console.error('Failed to connect wallet', error);
    }
  }
}
