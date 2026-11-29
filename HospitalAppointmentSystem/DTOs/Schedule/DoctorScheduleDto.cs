
namespace HospitalAppointmentSystem.DTOs.Schedule;

public class DoctorScheduleDto
{
    public int DoctorScheduleId { get; set; }

    public int DoctorId { get; set; }

    public string DayOfWeek { get; set; } = string.Empty;

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int SlotDurationMinutes { get; set; }

    public bool IsAvailable { get; set; }
}
