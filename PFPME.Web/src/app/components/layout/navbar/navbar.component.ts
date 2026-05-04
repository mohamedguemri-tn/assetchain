import { Component, EventEmitter, Output, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { WalletService } from '../../../services/wallet/wallet.service';
import { AuthService } from '../../../core/services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule],
  template: `
    <header class="h-16 bg-white border-b border-slate-200 flex items-center justify-between px-8 sticky top-0 z-30 shadow-sm">
      <!-- Left: Page Title / Breadcrumbs (Optional) -->
      <div class="flex items-center gap-4">
        <h2 class="text-lg font-bold text-slate-800">{{ pageTitle }}</h2>
      </div>

      <!-- Right: Wallet & Profile -->
      <div class="flex items-center gap-4">
        <!-- Wallet Connection -->
        <button (click)="address ? disconnect() : connect()" 
                [class]="address ? 'bg-brand-50 text-brand-700 border-brand-200' : 'bg-brand-600 text-white hover:bg-brand-700'"
                class="flex items-center gap-2 px-4 py-2 rounded-xl text-sm font-semibold border transition-all">
          <i class="fas fa-wallet"></i>
          <span>{{ address ? (address | slice:0:6) + '...' + (address | slice:-4) : 'Connect Wallet' }}</span>
        </button>

        <!-- Notifications (Placeholder) -->
        <button class="p-2 text-slate-400 hover:text-brand-600 transition-colors relative">
          <i class="far fa-bell text-xl"></i>
          <span class="absolute top-1.5 right-1.5 h-2 w-2 bg-danger rounded-full ring-2 ring-white"></span>
        </button>

        <!-- Profile Dropdown -->
        <div class="flex items-center gap-3 pl-4 border-l border-slate-200">
          <div class="text-right hidden sm:block">
            <p class="text-sm font-bold text-slate-800 leading-none">{{ userName }}</p>
            <p class="text-xs font-medium text-slate-500 mt-1 uppercase tracking-wider">{{ userRole }}</p>
          </div>
          <button (click)="logout()" class="h-10 w-10 bg-slate-100 rounded-xl flex items-center justify-center hover:bg-brand-50 hover:text-brand-600 transition-all">
            <i class="fas fa-sign-out-alt"></i>
          </button>
        </div>
      </div>
    </header>
  `
})
export class NavbarComponent {
  @Input() pageTitle = 'Dashboard';
  @Input() address: string | null = null;
  @Output() onConnect = new EventEmitter<void>();

  userName = 'User';
  userRole = 'Role';

  constructor(
    private walletService: WalletService,
    private authService: AuthService,
    private router: Router
  ) {
    this.userName = this.authService.getUserName() || 'Guest';
    this.userRole = this.authService.getRole()?.replace('_', ' ') || 'Member';
  }

  async connect() {
    this.onConnect.emit();
  }

  disconnect() {
    // Logic to disconnect wallet if supported
    this.address = null;
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/auth/login']);
  }
}
