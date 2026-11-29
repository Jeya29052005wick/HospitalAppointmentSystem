using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Interfaces.Repositories;

public interface IPatientRepository
{
    Task<Patient?> GetByUserIdAsync(int userId);

    Task<Patient?> GetByIdAsync(int patientId);

    Task<List<Patient>> GetAllAsync();

    Task AddAsync(Patient patient);

    Task SaveChangesAsync();
}