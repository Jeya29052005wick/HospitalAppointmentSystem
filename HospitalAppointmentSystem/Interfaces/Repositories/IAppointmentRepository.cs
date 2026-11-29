
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Interfaces.Repositories
{
    public interface IAppointmentRepository
    {
        Task<List<Appointment>> GetAllAsync();

        Task<Appointment?> GetByIdAsync(int appointmentId);

        Task<Appointment> CreateAsync(Appointment appointment);

        Task<Appointment?> UpdateAsync(
            int appointmentId,
            Appointment appointment);

        Task<bool> DeleteAsync(int appointmentId);
    }
}
