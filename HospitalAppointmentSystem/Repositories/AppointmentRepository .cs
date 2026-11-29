
using Microsoft.EntityFrameworkCore;
using HospitalAppointmentSystem.Models;
using HospitalAppointmentSystem.Interfaces.Repositories;
using HospitalAppointmentSystem.Data;

namespace HospitalAppointmentSystem.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly ApplicationDbContext _context;

        public AppointmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Appointment?> GetByIdAsync(int appointmentId)
        {
            return await _context.Appointments
                .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);
        }

        public async Task<Appointment> CreateAsync(Appointment appointment)
        {
            _context.Appointments.Add(appointment);

            await _context.SaveChangesAsync();

            return appointment;
        }

        public async Task<Appointment?> UpdateAsync(
            int appointmentId,
            Appointment appointment)
        {
            var existingAppointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

            if (existingAppointment == null)
            {
                return null;
            }

            existingAppointment.PatientId = appointment.PatientId;
            existingAppointment.DoctorId = appointment.DoctorId;
            existingAppointment.DepartmentId = appointment.DepartmentId;
            existingAppointment.DoctorScheduleId = appointment.DoctorScheduleId;
            existingAppointment.AppointmentDate = appointment.AppointmentDate;
            existingAppointment.StartTime = appointment.StartTime;
            existingAppointment.EndTime = appointment.EndTime;
            existingAppointment.Status = appointment.Status;
            existingAppointment.Reason = appointment.Reason;

            await _context.SaveChangesAsync();

            return existingAppointment;
        }

        public async Task<bool> DeleteAsync(int appointmentId)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

            if (appointment == null)
            {
                return false;
            }

            _context.Appointments.Remove(appointment);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
