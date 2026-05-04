import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-public-layout',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="min-h-screen flex flex-col bg-white">
      <!-- Public Header -->
      <nav class="h-20 bg-white/80 backdrop-blur-md border-b border-slate-100 flex items-center justify-between px-8 md:px-16 sticky top-0 z-50 shadow-sm">
        <div class="flex items-center gap-2">
          <div class="h-10 w-10 bg-brand-600 rounded-xl flex items-center justify-center text-white shadow-lg shadow-brand-200">
            <i class="fas fa-chart-line"></i>
          </div>
          <span class="text-2xl font-bold text-slate-900 tracking-tight">AssetChain</span>
        </div>

        <div class="hidden md:flex items-center gap-8">
          <a routerLink="/home" routerLinkActive="text-brand-600" class="font-semibold text-slate-600 hover:text-brand-600 transition-colors">Accueil</a>
          <a routerLink="/marketplace" routerLinkActive="text-brand-600" class="font-semibold text-slate-600 hover:text-brand-600 transition-colors">Marketplace</a>
          <a routerLink="/about" class="font-semibold text-slate-600 hover:text-brand-600 transition-colors">À propos</a>
        </div>

        <div class="flex items-center gap-4">
          @if (!isLoggedIn) {
            <a routerLink="/auth/login" class="px-5 py-2.5 font-bold text-slate-700 hover:text-brand-600 transition-colors">Connexion</a>
            <a routerLink="/auth/register" class="btn-brand shadow-xl shadow-brand-200 px-6">S'inscrire</a>
          } @else {
            <a [routerLink]="dashboardLink" class="btn-brand px-6">Tableau de Bord</a>
          }
        </div>
      </nav>

      <!-- Page Content -->
      <main class="flex-1">
        <router-outlet></router-outlet>
      </main>

      <!-- Public Footer -->
      <footer class="bg-slate-900 text-slate-400 py-16 px-8 md:px-16">
        <div class="max-w-7xl mx-auto grid grid-cols-1 md:grid-cols-4 gap-12">
          <div class="col-span-1 md:col-span-1">
            <div class="flex items-center gap-2 text-white mb-6">
              <i class="fas fa-chart-line text-brand-500 text-2xl"></i>
              <span class="text-2xl font-bold tracking-tight">AssetChain</span>
            </div>
            <p class="text-sm leading-relaxed">
              La plateforme leader pour la tokenisation d'actifs réels et le financement des PME via la blockchain.
            </p>
          </div>
          
          <div>
            <h4 class="text-white font-bold mb-6">Plateforme</h4>
            <ul class="space-y-4 text-sm">
              <li><a href="#" class="hover:text-white transition-colors">Marketplace</a></li>
              <li><a href="#" class="hover:text-white transition-colors">Projets</a></li>
              <li><a href="#" class="hover:text-white transition-colors">Investisseurs</a></li>
            </ul>
          </div>

          <div>
            <h4 class="text-white font-bold mb-6">Entreprise</h4>
            <ul class="space-y-4 text-sm">
              <li><a href="#" class="hover:text-white transition-colors">À propos</a></li>
              <li><a href="#" class="hover:text-white transition-colors">Contact</a></li>
              <li><a href="#" class="hover:text-white transition-colors">Blog</a></li>
            </ul>
          </div>

          <div>
            <h4 class="text-white font-bold mb-6">Légal</h4>
            <ul class="space-y-4 text-sm">
              <li><a href="#" class="hover:text-white transition-colors">Confidentialité</a></li>
              <li><a href="#" class="hover:text-white transition-colors">CGU</a></li>
              <li><a href="#" class="hover:text-white transition-colors">Mentions légales</a></li>
            </ul>
          </div>
        </div>
        <div class="max-w-7xl mx-auto mt-16 pt-8 border-t border-slate-800 text-center text-xs">
          <p>&copy; 2026 AssetChain Platform. Tous droits réservés.</p>
        </div>
      </footer>
    </div>
  `
})
export class PublicLayoutComponent {
  isLoggedIn = false;
  dashboardLink = '/pme-dashboard';

  constructor(private authService: AuthService) {
    this.isLoggedIn = this.authService.isAuthenticated();
    this.updateDashboardLink();
  }

  updateDashboardLink() {
    const role = this.authService.getRole();
    if (role === 'INVESTISSEUR') this.dashboardLink = '/investor-dashboard';
    else if (role === 'GARANT') this.dashboardLink = '/garant';
    else if (role === 'ADMIN' || role === 'AUT') this.dashboardLink = '/admin';
    else this.dashboardLink = '/pme-dashboard';
  }
}
