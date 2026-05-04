import { CommonModule } from "@angular/common";
import { Component, OnInit } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { Router } from "@angular/router";
import { AuthService } from "../../services/auth.service";
import { TypeProprietaireService } from "../../services/type-propriet/type-propriet.service";

@Component({
  selector: 'app-login',
  imports: [CommonModule, FormsModule],
  standalone: true,
  templateUrl: './login.component.html'
})
export class LoginComponent implements OnInit {
  email: string = '';
  password: string = '';
  nomAbreger: string = '';
  error: string = '';

  isLoading: boolean = false;
  isLogin: boolean = true;
  formSubmitted: boolean = false;
  successMessage: string = '';

  constructor(
    private router: Router,
    private authService: AuthService,
    private typeProprietaireService: TypeProprietaireService
  ) { }

  ngOnInit(): void {
    if (this.authService.isLoggedIn()) {
      this.redirectBasedOnUserType();
    }
  }

  redirectBasedOnUserType(): void {
    const userType = this.authService.getUserType();
    const route = this.typeProprietaireService.getRedirectRoute(userType);
    this.router.navigate([route]);
  }

  onLogin(): void {
    this.formSubmitted = true;
    if (!this.email || !this.password) return;

    this.isLoading = true;
    this.error = '';

    this.authService.login(this.email, this.password).subscribe({
      next: () => {
        this.isLoading = false;
        this.redirectBasedOnUserType();
      },
      error: (err) => {
         // Pour déboguer
        this.error = this.getErrorMessage(err);
        this.isLoading = false;
      }
    });
  }

  onRegister(): void {
    this.formSubmitted = true;
    if (!this.email || !this.password || !this.nomAbreger) return;

    this.isLoading = true;
    this.error = '';
    this.successMessage = '';

    this.authService.register(this.email, this.password, this.nomAbreger).subscribe({
      next: () => {
        this.isLoading = false;
        this.successMessage = 'Inscription réussie! Vous pouvez maintenant vous connecter.';
        this.email = '';
        this.password = '';
        this.nomAbreger = '';
        this.isLogin = true;
        this.formSubmitted = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.error = this.getErrorMessage(err);
        this.successMessage = '';
      }
    });
  }

  toggleForm(): void {
    this.isLogin = !this.isLogin;
    this.error = '';
    this.formSubmitted = false;
  }

  private getErrorMessage(error: any): string {
    // Puisque AuthService gère maintenant le message, on utilise simplement error.message
    return error.message || 'Une erreur est survenue. Veuillez réessayer.';
  }
}
