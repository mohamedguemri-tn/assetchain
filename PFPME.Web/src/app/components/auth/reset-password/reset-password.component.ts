import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-reset-password',
  imports: [ReactiveFormsModule, RouterModule, CommonModule],
  templateUrl: './reset-password.component.html',
  styleUrl: './reset-password.component.css'
})

export class ResetPasswordComponent implements OnInit {
  resetForm: FormGroup;
  userId = '';
  token = '';
  errorMessage = '';
  successMessage = '';
  isLoading = false;
  serverErrors: string[] = [];
  step = 1; 

    showPassword = false;
showConfirmPassword = false;

  constructor(
    private route: ActivatedRoute,
    private fb: FormBuilder,
    private router: Router,
    private authService: AuthService
  ) {


    this.resetForm = this.fb.group({
  newPassword: ['', [Validators.required, Validators.minLength(6)]],
  confirmpassword: ['', [Validators.required, Validators.minLength(6)]],
}, { validators: this.passwordMatchValidator });
  }

  ngOnInit(): void {
    this.userId = this.route.snapshot.queryParamMap.get('userId') || '';
    this.token = this.route.snapshot.queryParamMap.get('token') || '';

    if (!this.userId || !this.token) {
      this.errorMessage = "Lien invalide ou expiré.";
    }
  }

    
togglePasswordVisibility() {
  this.showPassword = !this.showPassword;
}

toggleConfirmPasswordVisibility() {
  this.showConfirmPassword = !this.showConfirmPassword;
}


   passwordMatchValidator(form: FormGroup) {
  const password = form.get('newPassword')?.value;
  const confirmPassword = form.get('confirmpassword')?.value;
  return password === confirmPassword ? null : { passwordMismatch: true };
}


  onSubmit(): void {
    this.isLoading = true;
    if (this.resetForm.invalid) return;

    const payload = {
      userId: this.userId,
      token: this.token,
      newPassword: this.resetForm.value.newPassword
    };

    this.authService.resetPassword({
  userId: this.userId,
  token: this.token,
  newPassword: this.resetForm.value.newPassword
}).subscribe({
  next: () => {
    this.successMessage = "Mot de passe réinitialisé avec succès.";
    this.step++;
    this.isLoading = false;
    setTimeout(() => this.router.navigate(['/auth/login']), 3000);
  },
error: (err) => {
  this.step++;
  this.isLoading = false;

  this.serverErrors = [];

if (err.error?.errors) {
  this.serverErrors = err.error.errors.map((e: any) => e.description || e);
}
else if (err.error?.message) {
    // Single error message
    this.errorMessage = err.error.message;
    this.serverErrors.push(err.error.message);
  } else {
    this.serverErrors.push("Une erreur inconnue est survenue.");
  }
}

});




  }
}
