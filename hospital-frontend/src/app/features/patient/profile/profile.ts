import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { PatientService } from '../../../services/patient';
import { Patient, UpdatePatientRequest } from '../../../core/models/patient.model';

@Component({
  selector: 'app-profile',
  imports: [CommonModule, FormsModule],
  templateUrl: './profile.html',
  styleUrl: './profile.css'
})
export class ProfileComponent implements OnInit {

  readonly patient = signal<Patient | null>(null);
  readonly isLoading = signal(true);
  readonly isSaving = signal(false);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');

  constructor(private patientService: PatientService) {}

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    this.patientService.getMyProfile().subscribe({
      next: (response: Patient) => {
        this.patient.set(response);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load profile.');
        this.isLoading.set(false);
      }
    });
  }

  updateProfile(): void {
    const current = this.patient();

    if (!current) {
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');

    const request: UpdatePatientRequest = {
      fullName: current.fullName,
      phoneNumber: current.phoneNumber,
      dateOfBirth: current.dateOfBirth,
      gender: current.gender,
      address: current.address
    };

    this.patientService.updateMyProfile(request).subscribe({
      next: (response: Patient) => {
        this.patient.set(response);
        this.isSaving.set(false);
        this.successMessage.set('Profile updated successfully.');
      },
      error: () => {
        this.isSaving.set(false);
        this.errorMessage.set('Profile update failed.');
      }
    });
  }
}