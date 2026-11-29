using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.Interfaces.Repositories;
using HospitalAppointmentSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Repositories;

public class DoctorScheduleRepository : IDoctorScheduleRepository
{
    private readonly ApplicationDbContext _context;

    public DoctorScheduleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DoctorSchedule>> GetByDoctorIdAsync(int doctorId)
    {
        return await _context.DoctorSchedules
            .Where(s => s.DoctorId == doctorId)
            .OrderBy(s => s.DayOfWeek)
            .ThenBy(s => s.StartTime)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<DoctorSchedule?> GetByIdAsync(int scheduleId)
    {
        return await _context.DoctorSchedules
            .FirstOrDefaultAsync(s => s.DoctorScheduleId == scheduleId);
    }

    public async Task<bool> DoctorExistsAsync(int doctorId)
    {
        return await _context.Doctors
            .AnyAsync(d => d.DoctorId == doctorId);
    }

    public async Task<bool> IsDoctorActiveAsync(int doctorId)
    {
        return await _context.Doctors
            .AnyAsync(d => d.DoctorId == doctorId && d.IsActive);
    }

    public async Task AddAsync(DoctorSchedule schedule)
    {
        await _context.DoctorSchedules.AddAsync(schedule);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(DoctorSchedule schedule)
    {
        await _context.SaveChangesAsync();
    }
}