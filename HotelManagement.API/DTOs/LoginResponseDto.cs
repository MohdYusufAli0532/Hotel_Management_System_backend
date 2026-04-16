namespace HotelManagement.API.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public UserResponseDto User { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
