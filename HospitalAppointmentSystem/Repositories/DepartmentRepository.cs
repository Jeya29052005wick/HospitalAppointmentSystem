using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.Interfaces.Repositories;
using HospitalAppointmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly ApplicationDbContext _context;

    public DepartmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _context.Departments
            .Include(d => d.DoctorDepartments)
                .ThenInclude(dd => dd.Doctor)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Department?> GetByIdAsync(int departmentId)
    {
        return await _context.Departments
            .Include(d => d.DoctorDepartments)
                .ThenInclude(dd => dd.Doctor)
            .FirstOrDefaultAsync(d => d.DepartmentId == departmentId);
    }

    public async Task AddAsync(Department department)
    {
        await _context.Departments.AddAsync(department);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Department department)
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> SetActiveAsync(int departmentId, bool isActive)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.DepartmentId == departmentId);

        if (department == null)
            return false;

        department.IsActive = isActive;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsByNameAsync(string departmentName)
    {
        var normalizedName = departmentName.Trim().ToLower();

        return await _context.Departments
            .AnyAsync(d => d.DepartmentName.ToLower() == normalizedName);
    }
}