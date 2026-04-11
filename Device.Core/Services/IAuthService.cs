using Device.Core.Auth_Dtos;
using Device.Core.Models;

namespace Device.Core.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> RefreshTokenAsync(string refreshToken);
        Task<bool> RevokeTokenAsync(string refreshToken);
        Task<User> GetCurrentUserAsync(string userId);
    }
}
