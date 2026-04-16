using System.ComponentModel.DataAnnotations;

namespace HotelManagement.API.DTOs
{
    public class RoomResponseDto
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public string HotelName { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public int MaxOccupancy { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Amenities { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }

    public class CreateRoomDto
    {
        [Required]
        public int HotelId { get; set; }

        [Required]
        [StringLength(20)]
        public string RoomNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string RoomType { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(1, 100000)]
        public decimal PricePerNight { get; set; }

        [Required]
        [Range(1, 20)]
        public int MaxOccupancy { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
        public string Amenities { get; set; } = string.Empty;
    }

    public class RoomAvailabilityDto
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; }
        public List<DateRangeDto> BookedDates { get; set; } = new();
    }

    public class DateRangeDto
    {
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
    }
}
