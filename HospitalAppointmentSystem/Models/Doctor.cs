
namespace HospitalAppointmentSystem.Models;

public class Doctor
{
    public int DoctorId { get; set; }

    public int UserId { get; set; }

    public string LicenseNumber { get; set; } = string.Empty;

    public string Specialization { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public int YearsOfExperience { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<DoctorDepartment> DoctorDepartments { get; set; }
        = new List<DoctorDepartment>();

    public ICollection<DoctorSchedule> DoctorSchedules { get; set; }
        = new List<DoctorSchedule>();
}
