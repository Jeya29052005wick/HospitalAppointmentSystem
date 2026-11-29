using HospitalAppointmentSystem.Enums;

namespace HospitalAppointmentSystem.Models;

public class Patient
{
    public int PatientId { get; set; }

    public int UserId { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public string Address { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}