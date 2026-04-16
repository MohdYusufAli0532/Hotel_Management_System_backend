using System.ComponentModel.DataAnnotations;

namespace HotelManagement.API.DTOs
{
    public class HotelSearchDto
    {
        public string? Location { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public int? Guests { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? RoomType { get; set; }
        public string? Amenities { get; set; }
        public string? SortBy { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class HotelResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Rating { get; set; }
        public int StarRating { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Amenities { get; set; } = string.Empty;
        public decimal PriceRangeMin { get; set; }
        public decimal PriceRangeMax { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public List<RoomResponseDto> Rooms { get; set; } = new();
    }

    public class HotelListResponseDto
    {
        public List<HotelResponseDto> Hotels { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class CreateHotelDto
    {
        [Required]
        [StringLength(150, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [StringLength(300)]
        public string Address { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Range(0, 5)]
        public double Rating { get; set; }

        [Range(1, 5)]
        public int StarRating { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
        public string Amenities { get; set; } = string.Empty;

        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal PriceRangeMin { get; set; }

        [Range(0, double.MaxValue)]
        public decimal PriceRangeMax { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public class UpdateHotelDto
    {
        [StringLength(150, MinimumLength = 2)]
        public string? Name { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(0, 5)]
        public double? Rating { get; set; }

        [Range(1, 5)]
        public int? StarRating { get; set; }

        public string? ImageUrl { get; set; }
        public string? Amenities { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public decimal? PriceRangeMin { get; set; }
        public decimal? PriceRangeMax { get; set; }
        public bool? IsActive { get; set; }
    }
}
