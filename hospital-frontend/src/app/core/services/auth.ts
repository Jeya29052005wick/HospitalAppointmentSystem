import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { API_BASE_URL } from '../config/api.config';
import { AuthResponse } from '../models/user.model';
import { LoginRequest } from '../models/auth.model';
import { RegisterPatientRequest } from '../models/patient.model';
import { TokenService } from './token';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly apiUrl = `${API_BASE_URL}/Auth`;

  constructor(
    private http: HttpClient,
    private tokenService: TokenService
  ) {}

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.apiUrl}/login`,
      request
    ).pipe(
      tap(response => {
        this.tokenService.setToken(response.token);
        this.tokenService.setRole(response.role);
        this.tokenService.setUser({
          userId: response.userId,
          fullName: response.fullName,
          email: response.email,
          role: response.role
        });
      })
    );
  }

  register(request: RegisterPatientRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.apiUrl}/register`,
      request
    );
  }

  logout(): void {
    this.tokenService.clear();
  }

  isLoggedIn(): boolean {
    return this.tokenService.isLoggedIn();
  }

  getRole(): string | null {
    return this.tokenService.getRole();
  }
}