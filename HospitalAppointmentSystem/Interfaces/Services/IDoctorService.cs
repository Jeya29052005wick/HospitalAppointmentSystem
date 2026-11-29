using HospitalAppointmentSystem.DTOs.Doctor;

namespace HospitalAppointmentSystem.Interfaces.Services;

public interface IDoctorService
{
    Task<IEnumerable<DoctorDto>> GetAllAsync();

    Task<DoctorDto?> GetByIdAsync(int doctorId);

    Task<DoctorDto?> GetByUserIdAsync(int userId);

    Task<IEnumerable<DoctorDto>> SearchAsync(string searchTerm);

    Task<IEnumerable<DoctorDto>> GetByDepartmentAsync(int departmentId);

    Task<DoctorDto> CreateAsync(CreateDoctorDto dto);

    Task<bool> UpdateAsync(int doctorId, CreateDoctorDto dto);

    Task<bool> SetActiveAsync(int doctorId, bool isActive);
}