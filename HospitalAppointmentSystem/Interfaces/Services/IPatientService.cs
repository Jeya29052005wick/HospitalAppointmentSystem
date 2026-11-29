using HospitalAppointmentSystem.DTOs.Patient;

namespace HospitalAppointmentSystem.Interfaces.Services;

public interface IPatientService
{
    Task<PatientDto?> GetMyProfileAsync(int userId);

    Task<PatientDto?> GetByIdAsync(int patientId);

    Task<List<PatientDto>> GetAllAsync();

    Task<PatientDto?> UpdateMyProfileAsync(
        int userId,
        UpdatePatientDto dto);
}