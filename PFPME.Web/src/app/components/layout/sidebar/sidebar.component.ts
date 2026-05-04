import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

interface NavItem {
  label: string;
  route: string;
  icon: string;
  roles: string[];
  children?: NavItem[];
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="h-screen w-72 bg-slate-900 text-slate-300 flex flex-col border-r border-slate-800 transition-all duration-300" [class.w-20]="isCollapsed">
      <!-- Logo Section -->
      <div class="p-6 flex items-center gap-3 border-b border-slate-800/50">
        <div class="h-10 w-10 bg-brand-600 rounded-xl flex items-center justify-center shrink-0 shadow-lg shadow-brand-900/50">
          <i class="fas fa-chart-line text-white"></i>
        </div>
        <span class="font-bold text-xl text-white tracking-tight overflow-hidden transition-all" [class.opacity-0]="isCollapsed">AssetChain</span>
      </div>

      <!-- Navigation -->
      <nav class="flex-1 px-4 py-6 space-y-1 overflow-y-auto custom-scrollbar">
        @for (item of filteredNavItems; track item.route) {
          <div>
            <a [routerLink]="item.route" 
               routerLinkActive="bg-brand-600 text-white shadow-lg shadow-brand-900/20"
               [routerLinkActiveOptions]="{exact: item.route === '/'}"
               class="flex items-center gap-3 px-3 py-3 rounded-xl transition-all duration-200 hover:bg-slate-800 hover:text-white group">
              <i [class]="item.icon + ' text-lg shrink-0 w-6 text-center group-hover:scale-110 transition-transform'"></i>
              <span class="font-semibold whitespace-nowrap transition-all duration-300" 
                    [class.opacity-0]="isCollapsed" 
                    [class.w-0]="isCollapsed">
                {{ item.label }}
              </span>
            </a>
            
            <!-- Sub-items (Admin only for now) -->
            @if (item.children && !isCollapsed && isRouteActive(item.route)) {
              <div class="mt-1 ml-9 space-y-1 border-l border-slate-800">
                @for (child of item.children; track child.route) {
                  <a [routerLink]="item.route + '/' + child.route"
                     routerLinkActive="text-brand-400 font-bold"
                     class="block py-2 px-4 text-sm hover:text-white transition-colors">
                    {{ child.label }}
                  </a>
                }
              </div>
            }
          </div>
        }
      </nav>

      <!-- Footer / Toggle -->
      <div class="p-4 border-t border-slate-800/50">
        <button (click)="isCollapsed = !isCollapsed" 
                class="w-full flex items-center gap-3 px-3 py-2.5 rounded-xl hover:bg-slate-800 transition-colors text-slate-400 hover:text-white">
          <i class="fas" [class.fa-indent]="isCollapsed" [class.fa-outdent]="!isCollapsed"></i>
          <span class="font-medium whitespace-nowrap" [class.hidden]="isCollapsed">Réduire le menu</span>
        </button>
      </div>
    </div>
  `,
  styles: [`
    .custom-scrollbar::-webkit-scrollbar { width: 4px; }
    .custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
    .custom-scrollbar::-webkit-scrollbar-thumb { background: #1e293b; border-radius: 10px; }
  `]
})
export class SidebarComponent {
  isCollapsed = false;

  navItems: NavItem[] = [
    { label: 'Accueil', route: '/home', icon: 'fas fa-home', roles: ['ANY'] },
    { label: 'Marketplace', route: '/marketplace', icon: 'fas fa-store', roles: ['ANY'] },
    { 
      label: 'PME Dashboard', 
      route: '/pme-dashboard', 
      icon: 'fas fa-building', 
      roles: ['GERANT_PME', 'MODERATEUR_PME'],
      children: [
        { label: 'Mes Actifs', route: '', icon: '', roles: [] },
        { label: 'Mes Prêts', route: '../prets', icon: '', roles: [] },
      ]
    },
    { label: 'Investisseur', route: '/investor-dashboard', icon: 'fas fa-wallet', roles: ['INVESTISSEUR'] },
    { label: 'Garant', route: '/garant', icon: 'fas fa-shield-halved', roles: ['GARANT'] },
    { 
      label: 'Administration', 
      route: '/admin', 
      icon: 'fas fa-user-gear', 
      roles: ['ADMIN'],
      children: [
        { label: 'Utilisateurs', route: 'users', icon: '', roles: [] },
        { label: 'Demandes PME', route: 'pending-pme', icon: '', roles: [] },
        { label: 'Secteurs', route: 'secteur-activt', icon: '', roles: [] },
        { label: 'Blockchain', route: 'parameters/blockchain', icon: '', roles: [] },
      ]
    },
  ];

  constructor(private authService: AuthService, private router: Router) {}

  get filteredNavItems() {
    const role = this.authService.getRole();
    return this.navItems.filter(item => 
      item.roles.includes('ANY') || 
      (role && item.roles.includes(role)) ||
      (role === 'ADMIN' && item.route !== '/home') // Admin sees everything except home in dashboard view
    );
  }

  isRouteActive(route: string): boolean {
    return this.router.url.startsWith(route);
  }
}
