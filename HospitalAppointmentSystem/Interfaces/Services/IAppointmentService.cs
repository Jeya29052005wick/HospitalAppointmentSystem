
using HospitalAppointmentSystem.DTOs.Appointment;

namespace HospitalAppointmentSystem.Interfaces.Services
{
    public interface IAppointmentService
    {
        Task<List<AppointmentDto>> GetAllAsync();

        Task<AppointmentDto?> GetByIdAsync(int appointmentId);

        Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto);

        Task<AppointmentDto?> UpdateAsync(
            int appointmentId,
            CreateAppointmentDto dto);

        Task<bool> DeleteAsync(int appointmentId);
    }
}
