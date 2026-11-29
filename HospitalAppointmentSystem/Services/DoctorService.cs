using HospitalAppointmentSystem.DTOs.Doctor;
using HospitalAppointmentSystem.Interfaces.Repositories;
using HospitalAppointmentSystem.Interfaces.Services;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Services;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;

    public DoctorService(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<IEnumerable<DoctorDto>> GetAllAsync()
    {
        var doctors = await _doctorRepository.GetAllAsync();

        return doctors.Select(MapToDto);
    }

    public async Task<DoctorDto?> GetByIdAsync(int doctorId)
    {
        var doctor = await _doctorRepository.GetByIdAsync(doctorId);

        return doctor == null ? null : MapToDto(doctor);
    }

    public async Task<DoctorDto?> GetByUserIdAsync(int userId)
    {
        var doctor = await _doctorRepository.GetByUserIdAsync(userId);

        return doctor == null ? null : MapToDto(doctor);
    }

    public async Task<IEnumerable<DoctorDto>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return Enumerable.Empty<DoctorDto>();

        var doctors = await _doctorRepository.SearchAsync(searchTerm.Trim());

        return doctors.Select(MapToDto);
    }

    public async Task<IEnumerable<DoctorDto>> GetByDepartmentAsync(int departmentId)
    {
        var doctors = await _doctorRepository.GetByDepartmentAsync(departmentId);

        return doctors.Select(MapToDto);
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto)
    {
        ValidateDoctor(dto);

        if (await _doctorRepository.GetByUserIdAsync(dto.UserId) != null)
        {
            throw new InvalidOperationException(
                "This user is already registered as a doctor.");
        }

        if (await _doctorRepository.ExistsByLicenseNumberAsync(dto.LicenseNumber.Trim()))
        {
            throw new InvalidOperationException(
                "License number already exists.");
        }

        var doctor = new Doctor
        {
            UserId = dto.UserId,
            LicenseNumber = dto.LicenseNumber.Trim(),
            Specialization = dto.Specialization.Trim(),
            ConsultationFee = dto.ConsultationFee,
            YearsOfExperience = dto.YearsOfExperience,
            IsActive = true
        };

        await _doctorRepository.AddAsync(doctor);

        return MapToDto(doctor);
    }

    public async Task<bool> UpdateAsync(int doctorId, CreateDoctorDto dto)
    {
        ValidateDoctor(dto);

        var doctor = await _doctorRepository.GetByIdAsync(doctorId);

        if (doctor == null)
            return false;

        if (doctor.UserId != dto.UserId &&
            await _doctorRepository.GetByUserIdAsync(dto.UserId) != null)
        {
            throw new InvalidOperationException(
                "This user is already registered as a doctor.");
        }

        var licenseNumber = dto.LicenseNumber.Trim();

        if (!string.Equals(
                doctor.LicenseNumber,
                licenseNumber,
                StringComparison.OrdinalIgnoreCase) &&
            await _doctorRepository.ExistsByLicenseNumberAsync(licenseNumber))
        {
            throw new InvalidOperationException(
                "License number already exists.");
        }

        doctor.UserId = dto.UserId;
        doctor.LicenseNumber = licenseNumber;
        doctor.Specialization = dto.Specialization.Trim();
        doctor.ConsultationFee = dto.ConsultationFee;
        doctor.YearsOfExperience = dto.YearsOfExperience;

        await _doctorRepository.UpdateAsync(doctor);

        return true;
    }

    public async Task<bool> SetActiveAsync(int doctorId, bool isActive)
    {
        return await _doctorRepository.SetActiveAsync(doctorId, isActive);
    }

    private static void ValidateDoctor(CreateDoctorDto dto)
    {
        if (dto.UserId <= 0)
            throw new ArgumentException("A valid UserId is required.");

        if (string.IsNullOrWhiteSpace(dto.LicenseNumber))
            throw new ArgumentException("License number is required.");

        if (string.IsNullOrWhiteSpace(dto.Specialization))
            throw new ArgumentException("Specialization is required.");

        if (dto.ConsultationFee < 0)
            throw new ArgumentException("Consultation fee cannot be negative.");

        if (dto.YearsOfExperience < 0 || dto.YearsOfExperience > 60)
            throw new ArgumentException(
                "Years of experience must be between 0 and 60.");
    }

    private static DoctorDto MapToDto(Doctor doctor)
    {
        return new DoctorDto
        {
            DoctorId = doctor.DoctorId,
            UserId = doctor.UserId,
            LicenseNumber = doctor.LicenseNumber,
            Specialization = doctor.Specialization,
            ConsultationFee = doctor.ConsultationFee,
            YearsOfExperience = doctor.YearsOfExperience,
            IsActive = doctor.IsActive
        };
    }
}