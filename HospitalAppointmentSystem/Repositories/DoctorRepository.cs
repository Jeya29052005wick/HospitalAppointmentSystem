using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.Interfaces.Repositories;
using HospitalAppointmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Repositories;

public class DoctorRepository : IDoctorRepository
{
    private readonly ApplicationDbContext _context;

    public DoctorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Doctor>> GetAllAsync()
    {
        return await _context.Doctors
            .Include(d => d.DoctorDepartments)
                .ThenInclude(dd => dd.Department)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Doctor?> GetByIdAsync(int doctorId)
    {
        return await _context.Doctors
            .Include(d => d.DoctorDepartments)
                .ThenInclude(dd => dd.Department)
            .Include(d => d.DoctorSchedules)
            .FirstOrDefaultAsync(d => d.DoctorId == doctorId);
    }

    public async Task<Doctor?> GetByUserIdAsync(int userId)
    {
        return await _context.Doctors
            .FirstOrDefaultAsync(d => d.UserId == userId);
    }

    public async Task<IEnumerable<Doctor>> SearchAsync(string searchTerm)
    {
        return await _context.Doctors
            .Where(d =>
                d.LicenseNumber.Contains(searchTerm) ||
                d.Specialization.Contains(searchTerm))
            .Include(d => d.DoctorDepartments)
                .ThenInclude(dd => dd.Department)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Doctor>> GetByDepartmentAsync(int departmentId)
    {
        return await _context.Doctors
            .Where(d => d.DoctorDepartments
                .Any(dd => dd.DepartmentId == departmentId))
            .Include(d => d.DoctorDepartments)
                .ThenInclude(dd => dd.Department)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(Doctor doctor)
    {
        await _context.Doctors.AddAsync(doctor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Doctor doctor)
    {
        _context.Doctors.Update(doctor);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> SetActiveAsync(int doctorId, bool isActive)
    {
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.DoctorId == doctorId);

        if (doctor == null)
            return false;

        doctor.IsActive = isActive;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ExistsByLicenseNumberAsync(string licenseNumber)
    {
        return await _context.Doctors
            .AnyAsync(d => d.LicenseNumber == licenseNumber);
    }
}