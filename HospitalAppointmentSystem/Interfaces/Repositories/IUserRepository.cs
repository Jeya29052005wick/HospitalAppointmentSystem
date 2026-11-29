using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<User?> GetByIdAsync(int userId);

    Task<bool> EmailExistsAsync(string email);

    Task AddAsync(User user);

    Task SaveChangesAsync();
}