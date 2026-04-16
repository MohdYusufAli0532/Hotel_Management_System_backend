using HotelManagement.API.DTOs;

namespace HotelManagement.API.Services
{
    public interface IAuthService
    {
        Task<UserResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
        Task<UserResponseDto> GetUserByIdAsync(int id);
    }
}
