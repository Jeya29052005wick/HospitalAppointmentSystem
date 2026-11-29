import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';

import { AuthService } from '../../../core/services/auth';
import { LoginRequest } from '../../../core/models/auth.model';
import { AuthResponse } from '../../../core/models/user.model';

@Component({
  selector: 'app-login',
  imports: [FormsModule, CommonModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class LoginComponent {

  email = '';
  password = '';

  readonly errorMessage = signal('');
  readonly isLoading = signal(false);

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  login(): void {
    this.errorMessage.set('');
    this.isLoading.set(true);

    const request: LoginRequest = {
      email: this.email,
      password: this.password
    };

    this.authService.login(request).subscribe({
      next: (response: AuthResponse) => {
        this.isLoading.set(false);

        switch (response.role) {
          case 'Admin':
            this.router.navigate(['/admin/dashboard']);
            break;

          case 'Doctor':
            this.router.navigate(['/doctor/dashboard']);
            break;

          case 'Patient':
            this.router.navigate(['/patient/dashboard']);
            break;

          default:
            this.errorMessage.set('Invalid user role.');
        }
      },

      error: (error: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(
          error.error?.message ?? 'Login failed. Please check your credentials.'
        );
      }
    });
  }
}