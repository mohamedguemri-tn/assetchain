import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-forgot-password',
  imports: [ReactiveFormsModule, RouterModule,CommonModule],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.css'
})
export class ForgotPasswordComponent {
  forgotPasswordForm: FormGroup;
  serverErrors: string[] = [];
  isLoading = false;


  constructor(
    private fb: FormBuilder,
    private _authService: AuthService,
    private _router: Router
  ) {
    this.forgotPasswordForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]]
    });
  }

  onSubmit(): void {
    if (this.forgotPasswordForm.valid) {
      this.isLoading = true;
    const email = this.forgotPasswordForm.value.email;

      this._authService.forgotPassword( email ).subscribe({
        next: () => {
          this.isLoading= false;
          this._router.navigate(['/auth/login']);  
        },
      error: (err) => {
        console.error('Forgot password failed', err);
        this.isLoading = false;
        this.serverErrors = [];

       if (err.status === 400) {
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


}
