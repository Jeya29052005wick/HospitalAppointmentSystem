using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Interfaces.Repositories;

public interface IDoctorScheduleRepository
{
    Task<IEnumerable<DoctorSchedule>> GetByDoctorIdAsync(int doctorId);

    Task<DoctorSchedule?> GetByIdAsync(int scheduleId);

    Task<bool> DoctorExistsAsync(int doctorId);

    Task<bool> IsDoctorActiveAsync(int doctorId);

    Task AddAsync(DoctorSchedule schedule);

    Task UpdateAsync(DoctorSchedule schedule);
}