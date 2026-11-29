using HospitalAppointmentSystem.DTOs.Auth;

namespace HospitalAppointmentSystem.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}