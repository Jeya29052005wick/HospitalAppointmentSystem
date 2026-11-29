
namespace HospitalAppointmentSystem.DTOs.Doctor;

public class DoctorDto
{
    public int DoctorId { get; set; }

    public int UserId { get; set; }

    public string LicenseNumber { get; set; } = string.Empty;

    public string Specialization { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public int YearsOfExperience { get; set; }

    public bool IsActive { get; set; }
}
