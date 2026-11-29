using HospitalAppointmentSystem.DTOs.Patient;
using HospitalAppointmentSystem.Enums;
using HospitalAppointmentSystem.Interfaces.Repositories;
using HospitalAppointmentSystem.Interfaces.Services;

namespace HospitalAppointmentSystem.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IUserRepository _userRepository;

    public PatientService(
        IPatientRepository patientRepository,
        IUserRepository userRepository)
    {
        _patientRepository = patientRepository;
        _userRepository = userRepository;
    }

    public async Task<PatientDto?> GetMyProfileAsync(int userId)
    {
        var patient = await _patientRepository.GetByUserIdAsync(userId);

        return patient == null ? null : MapToDto(patient);
    }

    public async Task<PatientDto?> GetByIdAsync(int patientId)
    {
        var patient = await _patientRepository.GetByIdAsync(patientId);

        return patient == null ? null : MapToDto(patient);
    }

    public async Task<List<PatientDto>> GetAllAsync()
    {
        var patients = await _patientRepository.GetAllAsync();

        return patients.Select(MapToDto).ToList();
    }

    public async Task<PatientDto?> UpdateMyProfileAsync(
        int userId,
        UpdatePatientDto dto)
    {
        var patient = await _patientRepository.GetByUserIdAsync(userId);

        if (patient == null)
        {
            return null;
        }

        if (!Enum.TryParse<Gender>(dto.Gender, true, out var gender))
        {
            throw new InvalidOperationException("Invalid gender.");
        }

        if (dto.DateOfBirth.Date >= DateTime.UtcNow.Date)
        {
            throw new InvalidOperationException("Invalid date of birth.");
        }

        patient.User.FullName = dto.FullName.Trim();
        patient.PhoneNumber = dto.PhoneNumber.Trim();
        patient.DateOfBirth = dto.DateOfBirth;
        patient.Gender = gender;
        patient.Address = dto.Address.Trim();

        await _patientRepository.SaveChangesAsync();

        return MapToDto(patient);
    }

    private static PatientDto MapToDto(
        HospitalAppointmentSystem.Models.Patient patient)
    {
        return new PatientDto
        {
            PatientId = patient.PatientId,
            UserId = patient.UserId,
            FullName = patient.User.FullName,
            Email = patient.User.Email,
            PhoneNumber = patient.PhoneNumber,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender.ToString(),
            Address = patient.Address
        };
    }
}