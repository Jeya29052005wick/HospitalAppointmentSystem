import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { API_BASE_URL } from '../core/config/api.config';
import { Patient, UpdatePatientRequest } from '../core/models/patient.model';

@Injectable({
  providedIn: 'root'
})
export class PatientService {

  private readonly apiUrl = `${API_BASE_URL}/Patients`;

  constructor(private http: HttpClient) {}

  getMyProfile(): Observable<Patient> {
    return this.http.get<Patient>(`${this.apiUrl}/me`);
  }

  updateMyProfile(request: UpdatePatientRequest): Observable<Patient> {
    return this.http.put<Patient>(`${this.apiUrl}/me`, request);
  }
}