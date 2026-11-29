
using HospitalAppointmentSystem.DTOs.Appointment;
using HospitalAppointmentSystem.Interfaces.Repositories;
using HospitalAppointmentSystem.Interfaces.Services;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;

        public AppointmentService(IAppointmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AppointmentDto>> GetAllAsync()
        {
            var appointments = await _repository.GetAllAsync();

            return appointments.Select(a => MapToDto(a)).ToList();
        }

        public async Task<AppointmentDto?> GetByIdAsync(int appointmentId)
        {
            var appointment = await _repository.GetByIdAsync(appointmentId);

            if (appointment == null)
            {
                return null;
            }

            return MapToDto(appointment);
        }

        public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto)
        {
            ValidateAppointment(dto);

            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                DepartmentId = dto.DepartmentId,
                DoctorScheduleId = dto.DoctorScheduleId,
                AppointmentDate = dto.AppointmentDate,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Status = dto.Status,
                Reason = dto.Reason,
                CreatedAt = DateTime.UtcNow
            };

            var createdAppointment =
                await _repository.CreateAsync(appointment);

            return MapToDto(createdAppointment);
        }

        public async Task<AppointmentDto?> UpdateAsync(
            int appointmentId,
            CreateAppointmentDto dto)
        {
            ValidateAppointment(dto);

            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                DepartmentId = dto.DepartmentId,
                DoctorScheduleId = dto.DoctorScheduleId,
                AppointmentDate = dto.AppointmentDate,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Status = dto.Status,
                Reason = dto.Reason
            };

            var updatedAppointment =
                await _repository.UpdateAsync(appointmentId, appointment);

            if (updatedAppointment == null)
            {
                return null;
            }

            return MapToDto(updatedAppointment);
        }

        public async Task<bool> DeleteAsync(int appointmentId)
        {
            return await _repository.DeleteAsync(appointmentId);
        }

        private static AppointmentDto MapToDto(Appointment appointment)
        {
            return new AppointmentDto
            {
                AppointmentId = appointment.AppointmentId,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                DepartmentId = appointment.DepartmentId,
                DoctorScheduleId = appointment.DoctorScheduleId,
                AppointmentDate = appointment.AppointmentDate,
                StartTime = appointment.StartTime,
                EndTime = appointment.EndTime,
                Status = appointment.Status,
                Reason = appointment.Reason,
                CreatedAt = appointment.CreatedAt
            };
        }

        private static void ValidateAppointment(CreateAppointmentDto dto)
        {
            if (dto.PatientId <= 0 ||
                dto.DoctorId <= 0 ||
                dto.DepartmentId <= 0)
            {
                throw new ArgumentException(
                    "PatientId, DoctorId and DepartmentId must be valid.");
            }

            if (dto.AppointmentDate.Date < DateTime.Today)
            {
                throw new ArgumentException(
                    "Appointment date cannot be in the past.");
            }

            if (dto.StartTime >= dto.EndTime)
            {
                throw new ArgumentException(
                    "EndTime must be greater than StartTime.");
            }

            if (string.IsNullOrWhiteSpace(dto.Status))
            {
                throw new ArgumentException("Status is required.");
            }
        }
    }
}
