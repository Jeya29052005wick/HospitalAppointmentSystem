export type AppointmentStatus = 'Pending' | 'Approved' | 'Rejected' | 'Cancelled';

export interface Appointment {
  appointmentId: number;
  patientId: number;
  doctorId: number;
  appointmentDate: string;
  appointmentTime: string;
  reason: string;
  status: AppointmentStatus;
}