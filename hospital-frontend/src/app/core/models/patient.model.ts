export type Gender = 'Male' | 'Female' | 'Other';

export interface Patient {
  patientId: number;
  userId: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  dateOfBirth: string;
  gender: Gender;
  address: string;
}

export interface UpdatePatientRequest {
  fullName: string;
  phoneNumber: string;
  dateOfBirth: string;
  gender: Gender;
  address: string;
}

export interface RegisterPatientRequest {
  fullName: string;
  email: string;
  password: string;
  phoneNumber: string;
  dateOfBirth: string;
  gender: Gender;
  address: string;
}