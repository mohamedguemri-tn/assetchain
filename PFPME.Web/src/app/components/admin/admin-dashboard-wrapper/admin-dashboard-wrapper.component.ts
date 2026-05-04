import { Component, HostListener, OnDestroy } from '@angular/core';
import { Router, NavigationEnd, RouterModule } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { filter } from 'rxjs/operators';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-admin-dashboard-wrapper',
  standalone: true,
  imports: [RouterModule,CommonModule],
  templateUrl: './admin-dashboard-wrapper.component.html',
  styleUrls: ['./admin-dashboard-wrapper.component.css']
})
export class AdminDashboardWrapperComponent implements OnDestroy {
  isSidebarOpen = false;
  isDesktop = window.innerWidth >= 768; // Match Tailwind md breakpoint
  showDropdown = false;
  isParametersActive = false;
  role: string = '';
  adminName = 'Administrateur';
  stats = {
    users: 120,
    roles: 5,
    pending: 8,
    approved: 110
  };

  showParametersLinks = false;

toggleParametersLinks() {
  this.showParametersLinks = !this.showParametersLinks;
}


  constructor(private authService: AuthService, private router: Router) {
    this.role = this.authService.getRole() || '';
    // Monitor route changes to highlight Parameters dropdown
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event: NavigationEnd) => {
      this.isParametersActive = event.urlAfterRedirects.includes('/admin/parameters') || 
                               event.urlAfterRedirects.includes('/admin/secteur-activt') || 
                               event.urlAfterRedirects.includes('/admin/owner-type');
      if (this.isDesktop) {
        this.isSidebarOpen = false; // Close sidebar on navigation in desktop view
        this.showDropdown = false; // Close dropdown on navigation in desktop view
      }
    });
  }

  toggleSidebar() {
    this.isSidebarOpen = !this.isSidebarOpen;
  }

  closeSidebar() {
    this.isSidebarOpen = false;
    this.showDropdown = false;
  }

  toggleDropdown(event?: Event) {
    event?.preventDefault(); // Prevent navigation
    this.showDropdown = !this.showDropdown;
  }

  @HostListener('window:resize', ['$event'])
  onResize(event: Event) {
    this.isDesktop = window.innerWidth >= 768;
    if (this.isDesktop) {
      this.isSidebarOpen = false; // Close sidebar on desktop
      this.showDropdown = false; // Close dropdown on desktop
    }
  }

  ngOnDestroy() {}
}