export type UserRole = 'Admin' | 'Doctor' | 'Patient';

export interface User {
  userId: number;
  fullName: string;
  email: string;
  role: UserRole;
}

export interface AuthResponse {
  userId: number;
  fullName: string;
  email: string;
  role: UserRole;
  token: string;
}