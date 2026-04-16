using System.ComponentModel.DataAnnotations;

namespace HotelManagement.API.DTOs
{
    public class CreateBookingDto
    {
        [Required]
        public int RoomId { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        [Required]
        [Range(1, 20)]
        public int GuestCount { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string GuestName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string GuestEmail { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string GuestPhone { get; set; } = string.Empty;

        [StringLength(500)]
        public string SpecialRequests { get; set; } = string.Empty;

        public string? PromoCode { get; set; }
    }

    public class BookingResponseDto
    {
        public int Id { get; set; }
        public string ReservationNumber { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public string HotelName { get; set; } = string.Empty;
        public string HotelLocation { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int GuestCount { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string GuestEmail { get; set; } = string.Empty;
        public string GuestPhone { get; set; } = string.Empty;
        public string SpecialRequests { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int NightsCount { get; set; }
        public decimal PricePerNight { get; set; }
        public PaymentResponseDto? Payment { get; set; }
    }

    public class BookingListDto
    {
        public List<BookingResponseDto> Bookings { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
