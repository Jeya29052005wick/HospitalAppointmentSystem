
namespace HospitalAppointmentSystem.DTOs.Appointment
{
    public class AppointmentDto
    {
        public int AppointmentId { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public int DepartmentId { get; set; }

        public int? DoctorScheduleId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? Reason { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
