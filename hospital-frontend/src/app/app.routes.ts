import { Routes } from '@angular/router';

import { LoginComponent } from './features/auth/login/login';
import { RegisterComponent } from './features/auth/register/register';

import { PatientLayoutComponent } from './layouts/patient-layout/patient-layout';

import { authGuard } from './core/guards/auth-guard';
import { roleGuard } from './core/guards/role-guard';

export const routes: Routes = [

  { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: 'login', component: LoginComponent },

  { path: 'register', component: RegisterComponent },

  {
    path: 'patient',
    component: PatientLayoutComponent,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Patient'] },
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/patient/dashboard/dashboard')
            .then(m => m.DashboardComponent)
      },
      {
        path: 'doctors',
        loadComponent: () =>
          import('./features/patient/doctors/doctors')
            .then(m => m.Doctors)
      },
      {
        path: 'appointments',
        loadComponent: () =>
          import('./features/patient/appointments/appointments')
            .then(m => m.Appointments)
      },
      {
        path: 'profile',
        loadComponent: () =>
          import('./features/patient/profile/profile')
            .then(m => m.ProfileComponent)
      }
    ]
  },

  { path: '**', redirectTo: 'login' }
];