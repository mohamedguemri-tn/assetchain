import { Routes } from '@angular/router';
import { RoleGuard } from './core/guards/role.guard';
import { LoginGuard } from './core/guards/login.guard';
import { UnauthorizedComponent } from './components/auth/unauthorized/unauthorized.component';
import { ActivateComponent } from './components/auth/activate/activate.component';
import { ResetPasswordComponent } from './components/auth/reset-password/reset-password.component';
import { HomeComponent } from './pages/home/home.component';
import { NotFoundComponent } from './components/not-found/not-found.component';
import { PublicLayoutComponent } from './components/layout/public-layout.component';
import { DashboardLayoutComponent } from './components/layout/dashboard-layout.component';

export const routes: Routes = [
  {
    path: '',
    component: PublicLayoutComponent,
    children: [
      { path: '', component: HomeComponent },
      { path: 'home', component: HomeComponent },
      {
        path: 'auth/login',
        loadComponent: () => import('./components/auth/login/login.component').then(m => m.LoginComponent),
        canActivate: [LoginGuard],
      },
      {
        path: 'auth/register',
        loadComponent: () => import('./components/auth/signup/signup.component').then(m => m.SignupComponent),
        canActivate: [LoginGuard],
      },
      {
        path: 'auth/forgot-password',
        loadComponent: () => import('./components/auth/forgot-password/forgot-password.component').then(m => m.ForgotPasswordComponent),
      },
      { path: 'reset-password', component: ResetPasswordComponent },
      { path: 'activate', component: ActivateComponent },
      {
        path: 'marketplace',
        loadComponent: () => import('./pages/marketplace/marketplace.component').then(m => m.MarketplaceComponent),
      },
    ]
  },

  {
    path: '',
    component: DashboardLayoutComponent,
    children: [
      {
        path: 'profile/:id',
        loadComponent: () => import('./components/user/user-profile/user-profile.component').then(m => m.UserProfileComponent),
      },
      {
        path: 'admin',
        canActivate: [RoleGuard],
        data: { roles: ['ADMIN'] },
        children: [
          { path: '', redirectTo: 'users', pathMatch: 'full' },
          {
            path: 'owner-type',
            loadComponent: () => import('./pages/type-propriet/type-proprietaire.component').then(m => m.TypeProprietaireComponent),
          },
          {
            path: 'parameters/blockchain',
            loadComponent: () => import('./pages/blockchainparam/blockchainparam.component').then(m => m.ParamBlockchainComponent),
          },
          {
            path: 'parameters/status',
            loadComponent: () => import('./pages/parmt-stat/statut.component').then(m => m.StatutComponent),
          },
          {
            path: 'parameters/asset-type',
            loadComponent: () => import('./pages/type-actif/type-actif.component').then(m => m.TypeActifComponent),
          },
          {
            path: 'secteur-activt',
            loadComponent: () => import('./pages/secteur-activt/secteur-activt.component').then(m => m.SecteurActiviteComponent),
          },
          {
            path: 'pending-users',
            loadComponent: () => import('./components/admin/users/pending-users-list/pending-users-list.component').then(m => m.PendingUsersListComponent),
          },
          {
            path: 'pending-pme',
            loadComponent: () => import('./components/admin/pme/pending-pme-list/pending-pme-list.component').then(m => m.PendingPmeListComponent),
          },
          {
            path: 'pending-users/:id',
            loadComponent: () => import('./components/admin/users/pending-user-details/pending-user-details.component').then(m => m.PendingUserDetailsComponent),
          },
          {
            path: 'pending-pme/:id',
            loadComponent: () => import('./components/admin/pme/pending-pme-details/pending-pme-details.component').then(m => m.pendingPmeDetailsComponent),
          },
          {
            path: 'users',
            loadComponent: () => import('./components/admin/users/all-users-list/all-users-list.component').then(m => m.AllUsersListComponent),
          },
        ]
      },
      {
        path: 'pme-dashboard',
        canActivate: [RoleGuard],
        data: { roles: ['GERANT_PME', 'MODERATEUR_PME', 'ADMIN'] },
        loadComponent: () => import('./pages/dashboard/pme-dashboard/pme-dashboard.component').then(m => m.PmeDashboardComponent)
      },
      {
        path: 'actifs',
        canActivate: [RoleGuard],
        data: { roles: ['GERANT_PME', 'MODERATEUR_PME', 'ADMIN'] },
        loadComponent: () => import('./pages/dashboard/pme-dashboard/pme-dashboard.component').then(m => m.PmeDashboardComponent),
      },
      {
        path: 'prets',
        canActivate: [RoleGuard],
        data: { roles: ['GERANT_PME', 'MODERATEUR_PME', 'ADMIN'] },
        loadComponent: () => import('./pages/dashboard/pme-dashboard/pret/pret.component').then(m => m.PretComponent),
      },
      {
        path: 'investor-dashboard',
        canActivate: [RoleGuard],
        data: { roles: ['INVESTISSEUR', 'ADMIN'] },
        loadComponent: () => import('./pages/dashboard/investor-dashboard/investor-dashboard.component').then(m => m.InvestorDashboardComponent),
      },
      {
        path: 'sme-funding',
        canActivate: [RoleGuard],
        data: { roles: ['INVESTISSEUR', 'ADMIN'] },
        loadComponent: () => import('./pages/sme-funding/sme-funding.component').then(m => m.SmeFundingComponent),
      },
      {
        path: 'portfolio',
        canActivate: [RoleGuard],
        data: { roles: ['INVESTISSEUR', 'ADMIN'] },
        loadComponent: () => import('./pages/portfolio/portfolio.component').then(m => m.PortfolioComponent),
      },
      {
        path: 'garant',
        canActivate: [RoleGuard],
        data: { roles: ['GARANT', 'ADMIN'] },
        loadComponent: () => import('./pages/dashboard/garant-dashboard/garant-dashboard.component').then(m => m.GarantDashboardComponent),
      },
    ]
  },

  {
    path: 'unauthorized',
    component: UnauthorizedComponent
  },
  { path: '**', component: NotFoundComponent }
];
