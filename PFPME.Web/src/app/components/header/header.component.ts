import { CommonModule } from '@angular/common';
import { Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { WalletService } from '../../services/wallet/wallet.service';
import { ShortenAddressPipe } from '../../shorten-address.pipe';
import { Subscription } from 'rxjs';


@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule, ShortenAddressPipe],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent implements OnInit,  OnDestroy {

  isLoggedIn = false;
  firstName = '';
  lastName = '';
  email = '';
  id = '';
  role = '' ;

    private authSub!: Subscription;
isMenuOpen = false;

// Listen for window resize events
  @HostListener('window:resize', ['$event'])
  onResize(event: Event) {
    if (window.innerWidth >= 768) { // Match the md breakpoint
      this.isMenuOpen = false; // Reset menu state on larger screens
    }
  }

    toggleMenu() {
    this.isMenuOpen = !this.isMenuOpen;
  }

  // Optional: Close menu when a link is clicked
  closeMenu() {
    this.isMenuOpen = false;
  }
  
  showDropdown = false;
  address: string = ''; // Store the connected wallet address
  balance: string = '';
  closeDropdown(): void {
    this.showDropdown = false;
  }

  constructor(private router: Router, public authService: AuthService, private walletService: WalletService) {}



    ngOnInit(): void {
    this.authSub = this.authService.authStatus$.subscribe(isLoggedIn => {
      this.isLoggedIn = isLoggedIn;
      if (isLoggedIn) {
    this.checkToken();
      } else {
        this.resetUserData();
      }
    });

    // Initial load in case already logged in
    if (this.authService.isAuthenticated()) {
      this.isLoggedIn = true;
    this.checkToken();
    }
  }

  checkToken(): void {
    const token = localStorage.getItem('auth_token');
    if (token) {
      try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        this.firstName = payload.firstname || '';
        this.lastName = payload.lastname || '';
        this.id = payload.sub || '';
        this.isLoggedIn = true;
        this.role = this.authService.getRole() || '';
      } catch (error) {
        console.error('Invalid token format:', error);
        this.resetUserData();
      }
    } else {
      this.resetUserData();
    }
  }

    ngOnDestroy(): void {
    this.authSub?.unsubscribe();
  }

  logout(): void {
    localStorage.removeItem('auth_token');
    localStorage.removeItem('refresh_token');
    this.resetUserData();
    this.router.navigate(['/auth/login']);
  }

  
  async connectWallet() {
    try {
      this.address = await this.walletService.connectWallet();
      alert('Wallet connected: ' + this.address);
    } catch (error) {
      alert('Error connecting wallet: ' + (error as Error).message);
    }
  }

  // Disconnect the wallet
  disconnectWallet() {
    this.address = '';
    this.balance = '';
    alert('Wallet disconnected');
  }

  private resetUserData(): void {
    this.isLoggedIn = false;
    this.firstName = '';
    this.lastName = '';
    this.email = '';
  }
}
