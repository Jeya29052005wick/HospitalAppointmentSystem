using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.DTOs.Doctor;

public class CreateDoctorDto
{
    [Range(1, int.MaxValue, ErrorMessage = "A valid UserId is required.")]
    public int UserId { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string LicenseNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Specialization { get; set; } = string.Empty;

    [Range(0, 100000)]
    public decimal ConsultationFee { get; set; }

    [Range(0, 60)]
    public int YearsOfExperience { get; set; }
}