using HospitalAppointmentSystem.DTOs.Department;
using HospitalAppointmentSystem.Interfaces.Repositories;
using HospitalAppointmentSystem.Interfaces.Services;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentService(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
    {
        var departments = await _departmentRepository.GetAllAsync();

        return departments.Select(MapToDto);
    }

    public async Task<DepartmentDto?> GetByIdAsync(int departmentId)
    {
        var department = await _departmentRepository.GetByIdAsync(departmentId);

        return department == null ? null : MapToDto(department);
    }

    public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
    {
        ValidateDepartment(dto);

        var departmentName = dto.DepartmentName.Trim();

        if (await _departmentRepository.ExistsByNameAsync(departmentName))
        {
            throw new InvalidOperationException(
                "Department already exists.");
        }

        var department = new Department
        {
            DepartmentName = departmentName,
            Description = dto.Description?.Trim(),
            IsActive = true
        };

        await _departmentRepository.AddAsync(department);

        return MapToDto(department);
    }

    public async Task<bool> UpdateAsync(
        int departmentId,
        CreateDepartmentDto dto)
    {
        ValidateDepartment(dto);

        var department = await _departmentRepository.GetByIdAsync(departmentId);

        if (department == null)
            return false;

        var departmentName = dto.DepartmentName.Trim();

        if (!string.Equals(
                department.DepartmentName,
                departmentName,
                StringComparison.OrdinalIgnoreCase) &&
            await _departmentRepository.ExistsByNameAsync(departmentName))
        {
            throw new InvalidOperationException(
                "Department already exists.");
        }

        department.DepartmentName = departmentName;
        department.Description = dto.Description?.Trim();

        await _departmentRepository.UpdateAsync(department);

        return true;
    }

    public async Task<bool> SetActiveAsync(int departmentId, bool isActive)
    {
        return await _departmentRepository.SetActiveAsync(
            departmentId,
            isActive);
    }

    private static void ValidateDepartment(CreateDepartmentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.DepartmentName))
        {
            throw new ArgumentException(
                "Department name is required.");
        }

        if (dto.DepartmentName.Trim().Length < 2 ||
            dto.DepartmentName.Trim().Length > 100)
        {
            throw new ArgumentException(
                "Department name must be between 2 and 100 characters.");
        }

        if (dto.Description?.Length > 300)
        {
            throw new ArgumentException(
                "Department description cannot exceed 300 characters.");
        }
    }

    private static DepartmentDto MapToDto(Department department)
    {
        return new DepartmentDto
        {
            DepartmentId = department.DepartmentId,
            DepartmentName = department.DepartmentName,
            Description = department.Description,
            IsActive = department.IsActive
        };
    }
}