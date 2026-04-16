namespace HotelManagement.API.Models
{
    public class Room
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public Hotel Hotel { get; set; } = null!;
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public int MaxOccupancy { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Amenities { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public List<Booking> Bookings { get; set; } = new();
    }
}
