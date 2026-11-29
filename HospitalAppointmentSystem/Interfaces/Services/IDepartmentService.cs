using HospitalAppointmentSystem.DTOs.Department;

namespace HospitalAppointmentSystem.Interfaces.Services;

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentDto>> GetAllAsync();

    Task<DepartmentDto?> GetByIdAsync(int departmentId);

    Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto);

    Task<bool> UpdateAsync(int departmentId, CreateDepartmentDto dto);

    Task<bool> SetActiveAsync(int departmentId, bool isActive);
}