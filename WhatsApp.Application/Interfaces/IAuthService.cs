using WhatsApp.Application.DTOs;

namespace WhatsApp.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    string GenerateJwtToken(int userId, string email, string role);
}
