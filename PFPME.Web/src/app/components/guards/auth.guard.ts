// auth.guard.ts
import { Injectable } from '@angular/core';
import { CanActivate, Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService } from '../../services/auth.service';


@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {
  constructor(private auth: AuthService, private router: Router) { }

  canActivate(route: ActivatedRouteSnapshot): boolean {
    if (!this.auth.currentUserValue) {
      this.router.navigate(['/auth/login']);
      return false;
    }

    // Vérification des rôles pour les routes protégées
    const expectedRole = route.data['expectedRole'];

    if (expectedRole === 'investisseur' && !this.auth.isInvestisseur) {
      this.router.navigate(['/access-denied']);
      return false;
    }

    if (expectedRole === 'pme' && !this.auth.isPme) {
      this.router.navigate(['/access-denied']);
      return false;
    }

    if (expectedRole === 'garant' && !this.auth.isGarant) {
      this.router.navigate(['/access-denied']);
      return false;
    }

    return true;
  }
}
