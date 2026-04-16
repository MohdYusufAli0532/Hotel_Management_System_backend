using HotelManagement.API.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Phone { get; set; }

    public string Role { get; set; }  // "Admin" or "Customer"

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Booking> Bookings { get; set; }
}