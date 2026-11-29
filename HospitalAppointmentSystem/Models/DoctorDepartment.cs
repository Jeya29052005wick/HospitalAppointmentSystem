
namespace HospitalAppointmentSystem.Models;

public class DoctorDepartment
{
    public int DoctorDepartmentId { get; set; }

    public int DoctorId { get; set; }

    public int DepartmentId { get; set; }

    public Doctor Doctor { get; set; } = null!;

    public Department Department { get; set; } = null!;
}
