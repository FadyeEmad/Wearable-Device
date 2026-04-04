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
    
    // ==================== DTOs ====================
    
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    
    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "Patient", "Doctor", "Supervisor", "Admin"
        
        // Role-specific IDs (optional based on role)
        public int? PatientId { get; set; }
        public int? DoctorId { get; set; }
        public int? SupervisorId { get; set; }
    }
    
    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
        public UserDto User { get; set; }
    }
    
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public int? PatientId { get; set; }
        public int? DoctorId { get; set; }
        public int? SupervisorId { get; set; }
    }
}
