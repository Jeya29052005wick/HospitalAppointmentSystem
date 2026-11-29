using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.DTOs.Schedule;

public class CreateDoctorScheduleDto
{
    [Range(1, int.MaxValue, ErrorMessage = "A valid DoctorId is required.")]
    public int DoctorId { get; set; }

    [Required]
    [StringLength(15)]
    public string DayOfWeek { get; set; } = string.Empty;

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    [Range(1, 480)]
    public int SlotDurationMinutes { get; set; }

    public bool IsAvailable { get; set; } = true;
}