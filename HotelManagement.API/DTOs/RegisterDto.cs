using System.ComponentModel.DataAnnotations;

namespace HotelManagement.API.DTOs
{
    public class RegisterDto
    {
        
            [Required]
            [StringLength(100, MinimumLength = 3)]
            public string Name { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [Phone]
            public string Phone { get; set; }

            [Required]
            [MinLength(6)]
            public string Password { get; set; }

            [Required]
            [Compare("Password", ErrorMessage = "Passwords do not match")]
            public string ConfirmPassword { get; set; }

            // Optional: Default role = Customer
            public string Role { get; set; } = "Customer";
        }
    }


