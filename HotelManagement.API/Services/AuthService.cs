using HotelManagement.API.Data;
using HotelManagement.API.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace HotelManagement.API.Services
{
    public class AuthService : IAuthService
    {

        private readonly AppDbContext _context;


        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
        }

        public async Task<UserResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            try
            {
              
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == registerDto.Email);

                if (existingUser != null)
                {
                    throw new Exception("User with this email already exists.");
                }

                // 🔐 Hash password using BCrypt
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

                // 👤 Create user entity
                var user = new User
                {
                    Name = registerDto.Name,
                    Email = registerDto.Email,
                    Phone = registerDto.Phone,
                    PasswordHash = passwordHash,

                 
                    Role = "Customer",

                    CreatedAt = DateTime.UtcNow
                };

             
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

              
                var response = new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt,
                    IsActive = true
                };

                return response;
            }
            catch (Exception ex)
            {
              
                throw new Exception($"Error while registering user: {ex.Message}");
            }
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == loginDto.Email);

            if (user == null)
                throw new UnauthorizedAccessException("Invalid email or password.");

            bool isValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);

            if (!isValid)
                throw new UnauthorizedAccessException("Invalid email or password.");

            // Generate token
            string token = GenerateJwtToken(user);
            var expiresAt = DateTime.UtcNow.AddMinutes(
                double.Parse(_config["JwtSettings:ExpiryMinutes"]!)
            );

            return new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = new UserResponseDto
                {
                    Id = user.Id,
                    FullName = user.Name,
                    Email = user.Email,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt,
                    IsActive = true
                }
            };
        }


        private string GenerateJwtToken(User user)
        {
            var secretKey = _config["JwtSettings:SecretKey"];
            var issuer = _config["JwtSettings:Issuer"];
            var audience = _config["JwtSettings:Audience"];
            var expiryMinutes = double.Parse(_config["JwtSettings:ExpiryMinutes"]!);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 🔥 ADDING ROLE CLAIM HERE
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("role", user.Role),   // ⬅ Role Included
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Name),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

        
