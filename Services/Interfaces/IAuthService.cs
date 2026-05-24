using Uproyecto.DTOs.Auth;

namespace Uproyecto.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);
        Task<AuthResponseDto?> RegisterAsync(RegisterResponseDto request);
    }
}
