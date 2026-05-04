import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { UserService } from '../../../core/services/user/user.service';
import { AuthService } from '../../../core/services/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-user-profile',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './user-profile.component.html',
  styleUrls: ['./user-profile.component.css']
})
export class UserProfileComponent implements OnInit {
  user: any = null;
  error: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private userService: UserService,
    private authService: AuthService
  ) {}
  routeId: string | null = null;
  loggedInUserId: string | null = null;

  ngOnInit(): void {
     this.routeId = this.route.snapshot.paramMap.get('id');
     this.loggedInUserId = this.authService.getId();

    // Security: only allow if user is admin or viewing their own profile
    const userRole = this.authService.getRole();
    if (userRole !== 'ADMIN' && this.routeId !== this.loggedInUserId) {
      this.error = 'Accès refusé.';
      return;
    }

    if (!this.routeId) {
      this.error = 'Identifiant utilisateur invalide.';
      return;
    }

    this.userService.getUserById(this.routeId).subscribe({
      next: (res) => {this.user = res
        
        if (!this.user) {
          this.error = 'Utilisateur non trouvé.';
        }
      },
      error: (err) => {
        this.error = 'Erreur lors du chargement de l\'utilisateur.';
        console.error(err);
      }
    });


  }
}
