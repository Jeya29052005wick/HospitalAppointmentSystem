using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Interfaces.Repositories;

public interface IDepartmentRepository
{
    Task<IEnumerable<Department>> GetAllAsync();

    Task<Department?> GetByIdAsync(int departmentId);

    Task AddAsync(Department department);

    Task UpdateAsync(Department department);

    Task<bool> SetActiveAsync(int departmentId, bool isActive);

    Task<bool> ExistsByNameAsync(string departmentName);
}