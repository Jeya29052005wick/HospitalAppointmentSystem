using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Interfaces.Repositories;

public interface IDoctorRepository
{
    Task<IEnumerable<Doctor>> GetAllAsync();

    Task<Doctor?> GetByIdAsync(int doctorId);

    Task<Doctor?> GetByUserIdAsync(int userId);

    Task<IEnumerable<Doctor>> SearchAsync(string searchTerm);

    Task<IEnumerable<Doctor>> GetByDepartmentAsync(int departmentId);

    Task AddAsync(Doctor doctor);

    Task UpdateAsync(Doctor doctor);

    Task<bool> SetActiveAsync(int doctorId, bool isActive);

    Task<bool> ExistsByLicenseNumberAsync(string licenseNumber);
}