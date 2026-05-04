import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';  // Adjust path if needed

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterModule
  ],
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  loginForm: FormGroup;
  serverErrors: string[] = [];
  isLoading = false;
  showPassword = false;


  constructor(
    private fb: FormBuilder,
    private _authService: AuthService,
    private _router: Router
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
  }

  onSubmit(): void {
    if (this.loginForm.valid) {
      this.isLoading = true;
      const { email, password } = this.loginForm.value;

      this._authService.login({ email, password }).subscribe({
        next: () => {
          this.isLoading= false;
          this._router.navigate(['/']);  // Navigate to home or dashboard on success
        },
      error: (err) => {
        console.error('Login failed', err);
        this.isLoading = false;
        this.serverErrors = [];

       if (err.status === 400) {
  // Validation errors (ASP.NET ModelState)
  if (err.error?.errors) {
    const validationErrors = Object.values(err.error.errors).flat();
    this.serverErrors.push(...(validationErrors as string[]));
  }

  // Other custom errors
  if (err.error?.erreurs) {
    this.serverErrors.push(...err.error.erreurs);
  }

  if (err.error?.message) {
    this.serverErrors.push(err.error.message);
  }

} else if (err.error?.message) {
  // For errors like 404, 401, 500 with { message: "..." }
  this.serverErrors = [err.error.message];
} else {
  this.serverErrors = ['Une erreur inattendue s’est produite.'];
}

// Remove duplicates
this.serverErrors = [...new Set(this.serverErrors)];

      }
      });
    }
  }

  togglePasswordVisibility() {
  this.showPassword = !this.showPassword;
}

}
