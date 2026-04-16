using HotelManagement.API.Data;
using HotelManagement.API.DTOs;
using HotelManagement.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HotelManagement.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly InMemoryDataStore _store;
        private readonly IConfiguration _config;

        public AuthService(InMemoryDataStore store, IConfiguration config)
        {
            _store = store;
            _config = config;
        }

        public Task<UserResponseDto> RegisterAsync(RegisterDto dto)
        {
            var existing = _store.Users.FirstOrDefault(u => u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
                throw new InvalidOperationException("A user with this email already exists.");

            var user = new User
            {
                Id = _store.NextUserId(),
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "Customer",
                LoyaltyPoints = 0,
                CreatedAt = DateTime.UtcNow,
                Bookings = new List<Booking>()
            };

            _store.Users.Add(user);

            return Task.FromResult(MapToUserDto(user));
        }

        public Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var user = _store.Users.FirstOrDefault(u => u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase));

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid email or password.");

            var expiryHours = double.TryParse(_config["Jwt:ExpiryHours"], out var h) ? h : 24;
            var expiresAt = DateTime.UtcNow.AddHours(expiryHours);
            var token = GenerateJwtToken(user, expiresAt);

            return Task.FromResult(new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = MapToUserDto(user)
            });
        }

        public Task<UserResponseDto> GetUserByIdAsync(int id)
        {
            var user = _store.Users.FirstOrDefault(u => u.Id == id)
                ?? throw new KeyNotFoundException("User not found.");
            return Task.FromResult(MapToUserDto(user));
        }

        private string GenerateJwtToken(User user, DateTime expiresAt)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "SuperSecretHotelManagementKey2024!"));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Name),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"] ?? "HotelManagement.API",
                audience: _config["Jwt:Audience"] ?? "HotelManagement.Client",
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static UserResponseDto MapToUserDto(User user) => new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role,
            LoyaltyPoints = user.LoyaltyPoints,
            CreatedAt = user.CreatedAt,
            IsActive = true
        };
    }
}
