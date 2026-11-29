
using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.DTOs.Department;

public class CreateDepartmentDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string DepartmentName { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }
}
