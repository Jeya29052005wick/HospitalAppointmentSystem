using HospitalAppointmentSystem.DTOs.Schedule;

namespace HospitalAppointmentSystem.Interfaces.Services;

public interface IDoctorScheduleService
{
    Task<IEnumerable<DoctorScheduleDto>> GetByDoctorIdAsync(int doctorId);

    Task<DoctorScheduleDto?> GetByIdAsync(int scheduleId);

    Task<DoctorScheduleDto> CreateAsync(CreateDoctorScheduleDto dto);

    Task<bool> UpdateAsync(int scheduleId, CreateDoctorScheduleDto dto);

    Task<bool> SetAvailabilityAsync(int scheduleId, bool isAvailable);
}