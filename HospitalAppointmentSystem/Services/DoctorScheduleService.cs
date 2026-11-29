using HospitalAppointmentSystem.DTOs.Schedule;
using HospitalAppointmentSystem.Interfaces.Repositories;
using HospitalAppointmentSystem.Interfaces.Services;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Services;

public class DoctorScheduleService : IDoctorScheduleService
{
    private readonly IDoctorScheduleRepository _scheduleRepository;

    public DoctorScheduleService(
        IDoctorScheduleRepository scheduleRepository)
    {
        _scheduleRepository = scheduleRepository;
    }

    public async Task<IEnumerable<DoctorScheduleDto>> GetByDoctorIdAsync(int doctorId)
    {
        if (doctorId <= 0)
            throw new ArgumentException("Invalid doctor ID.");

        var schedules = await _scheduleRepository.GetByDoctorIdAsync(doctorId);

        return schedules.Select(MapToDto);
    }

    public async Task<DoctorScheduleDto?> GetByIdAsync(int scheduleId)
    {
        if (scheduleId <= 0)
            throw new ArgumentException("Invalid schedule ID.");

        var schedule = await _scheduleRepository.GetByIdAsync(scheduleId);

        return schedule == null ? null : MapToDto(schedule);
    }

    public async Task<DoctorScheduleDto> CreateAsync(CreateDoctorScheduleDto dto)
    {
        ValidateSchedule(dto);

        if (!await _scheduleRepository.IsDoctorActiveAsync(dto.DoctorId))
        {
            throw new InvalidOperationException(
                "Doctor not found or inactive.");
        }

        var schedules = await _scheduleRepository.GetByDoctorIdAsync(dto.DoctorId);

        if (dto.IsAvailable && HasOverlap(schedules, dto))
        {
            throw new InvalidOperationException(
                "This schedule overlaps with an existing available schedule.");
        }

        var schedule = new DoctorSchedule
        {
            DoctorId = dto.DoctorId,
            DayOfWeek = NormalizeDay(dto.DayOfWeek),
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            SlotDurationMinutes = dto.SlotDurationMinutes,
            IsAvailable = dto.IsAvailable
        };

        await _scheduleRepository.AddAsync(schedule);

        return MapToDto(schedule);
    }

    public async Task<bool> UpdateAsync(
        int scheduleId,
        CreateDoctorScheduleDto dto)
    {
        ValidateSchedule(dto);

        var schedule = await _scheduleRepository.GetByIdAsync(scheduleId);

        if (schedule == null)
            return false;

        if (!await _scheduleRepository.IsDoctorActiveAsync(dto.DoctorId))
        {
            throw new InvalidOperationException(
                "Doctor not found or inactive.");
        }

        var schedules = await _scheduleRepository.GetByDoctorIdAsync(dto.DoctorId);

        if (dto.IsAvailable && HasOverlap(schedules, dto, scheduleId))
        {
            throw new InvalidOperationException(
                "This schedule overlaps with an existing available schedule.");
        }

        schedule.DoctorId = dto.DoctorId;
        schedule.DayOfWeek = NormalizeDay(dto.DayOfWeek);
        schedule.StartTime = dto.StartTime;
        schedule.EndTime = dto.EndTime;
        schedule.SlotDurationMinutes = dto.SlotDurationMinutes;
        schedule.IsAvailable = dto.IsAvailable;

        await _scheduleRepository.UpdateAsync(schedule);

        return true;
    }

    public async Task<bool> SetAvailabilityAsync(
        int scheduleId,
        bool isAvailable)
    {
        var schedule = await _scheduleRepository.GetByIdAsync(scheduleId);

        if (schedule == null)
            return false;

        if (isAvailable)
        {
            var schedules = await _scheduleRepository.GetByDoctorIdAsync(
                schedule.DoctorId);

            var dto = new CreateDoctorScheduleDto
            {
                DoctorId = schedule.DoctorId,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
                SlotDurationMinutes = schedule.SlotDurationMinutes,
                IsAvailable = true
            };

            if (HasOverlap(schedules, dto, scheduleId))
            {
                throw new InvalidOperationException(
                    "Cannot enable this schedule because it overlaps with another available schedule.");
            }
        }

        schedule.IsAvailable = isAvailable;

        await _scheduleRepository.UpdateAsync(schedule);

        return true;
    }

    private static void ValidateSchedule(CreateDoctorScheduleDto dto)
    {
        if (dto.DoctorId <= 0)
            throw new ArgumentException("A valid DoctorId is required.");

        if (string.IsNullOrWhiteSpace(dto.DayOfWeek) ||
            !Enum.TryParse<DayOfWeek>(dto.DayOfWeek, true, out _))
        {
            throw new ArgumentException(
                "Invalid day. Use Monday, Tuesday, Wednesday, Thursday, Friday, Saturday or Sunday.");
        }

        if (dto.StartTime >= dto.EndTime)
        {
            throw new ArgumentException(
                "End time must be later than start time.");
        }

        if (dto.SlotDurationMinutes <= 0 ||
            dto.SlotDurationMinutes > 480)
        {
            throw new ArgumentException(
                "Slot duration must be between 1 and 480 minutes.");
        }

        var totalMinutes = (dto.EndTime.ToTimeSpan() -
                            dto.StartTime.ToTimeSpan()).TotalMinutes;

        if (dto.SlotDurationMinutes > totalMinutes)
        {
            throw new ArgumentException(
                "Slot duration cannot exceed the total schedule duration.");
        }
    }

    private static string NormalizeDay(string day)
    {
        if (!Enum.TryParse<DayOfWeek>(day, true, out var parsedDay))
            throw new ArgumentException("Invalid day of the week.");

        return parsedDay.ToString();
    }

    private static bool HasOverlap(
        IEnumerable<DoctorSchedule> schedules,
        CreateDoctorScheduleDto dto,
        int excludeScheduleId = 0)
    {
        var day = NormalizeDay(dto.DayOfWeek);

        return schedules.Any(existing =>
            existing.DoctorScheduleId != excludeScheduleId &&
            existing.IsAvailable &&
            existing.DayOfWeek.Equals(
                day, StringComparison.OrdinalIgnoreCase) &&
            dto.StartTime < existing.EndTime &&
            dto.EndTime > existing.StartTime);
    }

    private static DoctorScheduleDto MapToDto(DoctorSchedule schedule)
    {
        return new DoctorScheduleDto
        {
            DoctorScheduleId = schedule.DoctorScheduleId,
            DoctorId = schedule.DoctorId,
            DayOfWeek = schedule.DayOfWeek,
            StartTime = schedule.StartTime,
            EndTime = schedule.EndTime,
            SlotDurationMinutes = schedule.SlotDurationMinutes,
            IsAvailable = schedule.IsAvailable
        };
    }
}