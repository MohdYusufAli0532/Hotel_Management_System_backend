using HotelManagement.API.Models;

namespace HotelManagement.API.Data
{
    /// <summary>
    /// In-memory data store — no database required. Pre-seeded with sample hotels, rooms, and an admin user.
    /// </summary>
    public class InMemoryDataStore
    {
        private static int _hotelIdSeq = 3;
        private static int _roomIdSeq = 7;
        private static int _userIdSeq = 2;
        private static int _bookingIdSeq = 1;
        private static int _paymentIdSeq = 1;

        public List<Hotel> Hotels { get; } = new();
        public List<Room> Rooms { get; } = new();
        public List<User> Users { get; } = new();
        public List<Booking> Bookings { get; } = new();
        public List<Payment> Payments { get; } = new();

        public int NextHotelId()   => Interlocked.Increment(ref _hotelIdSeq);
        public int NextRoomId()    => Interlocked.Increment(ref _roomIdSeq);
        public int NextUserId()    => Interlocked.Increment(ref _userIdSeq);
        public int NextBookingId() => Interlocked.Increment(ref _bookingIdSeq);
        public int NextPaymentId() => Interlocked.Increment(ref _paymentIdSeq);

        public InMemoryDataStore()
        {
            Seed();
        }

        private void Seed()
        {
            // --- Hotels ---
            var grandHotel = new Hotel
            {
                Id = 1,
                Name = "The Grand Palace",
                Location = "Downtown Dubai",
                City = "Dubai",
                Country = "UAE",
                Address = "Sheikh Zayed Road, Dubai",
                Description = "A luxurious 5-star hotel in the heart of Dubai with stunning city views.",
                Rating = 4.8,
                StarRating = 5,
                ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=800",
                Amenities = "Pool,Spa,Gym,Restaurant,Bar,Valet,WiFi,Concierge",
                PhoneNumber = "+971-4-000-1111",
                Email = "info@grandpalace.ae",
                PriceRangeMin = 350,
                PriceRangeMax = 1200,
                Latitude = 25.2048,
                Longitude = 55.2708,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-6)
            };

            var seasideResort = new Hotel
            {
                Id = 2,
                Name = "Seaside Serenity Resort",
                Location = "Jumeirah Beach",
                City = "Dubai",
                Country = "UAE",
                Address = "Jumeirah Beach Road, Dubai",
                Description = "Beachfront resort offering breathtaking sea views and world-class amenities.",
                Rating = 4.5,
                StarRating = 4,
                ImageUrl = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=800",
                Amenities = "Private Beach,Pool,Spa,Gym,Restaurants,Watersports,WiFi,Kids Club",
                PhoneNumber = "+971-4-000-2222",
                Email = "info@seasideresort.ae",
                PriceRangeMin = 200,
                PriceRangeMax = 800,
                Latitude = 25.2136,
                Longitude = 55.2695,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-4)
            };

            var cityInn = new Hotel
            {
                Id = 3,
                Name = "City Centre Inn",
                Location = "Business Bay",
                City = "Dubai",
                Country = "UAE",
                Address = "Business Bay, Dubai",
                Description = "Modern business hotel with convenient access to major attractions.",
                Rating = 4.1,
                StarRating = 3,
                ImageUrl = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=800",
                Amenities = "Gym,Restaurant,WiFi,Meeting Rooms,Airport Shuttle",
                PhoneNumber = "+971-4-000-3333",
                Email = "info@citycentreinn.ae",
                PriceRangeMin = 80,
                PriceRangeMax = 250,
                Latitude = 25.1865,
                Longitude = 55.2630,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-2)
            };

            // --- Rooms for Grand Palace ---
            var room1 = new Room { Id = 1, HotelId = 1, Hotel = grandHotel, RoomNumber = "101", RoomType = "Deluxe", Description = "Spacious deluxe room with city view", PricePerNight = 350, MaxOccupancy = 2, ImageUrl = "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=600", Amenities = "King Bed,AC,TV,Mini Bar,Safe", IsAvailable = true };
            var room2 = new Room { Id = 2, HotelId = 1, Hotel = grandHotel, RoomNumber = "201", RoomType = "Suite", Description = "Presidential suite with panoramic views", PricePerNight = 900, MaxOccupancy = 4, ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=600", Amenities = "King Bed,Living Room,Jacuzzi,AC,TV,Mini Bar,Butler", IsAvailable = true };
            var room3 = new Room { Id = 3, HotelId = 1, Hotel = grandHotel, RoomNumber = "102", RoomType = "Standard", Description = "Comfortable standard room", PricePerNight = 250, MaxOccupancy = 2, ImageUrl = "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=600", Amenities = "Queen Bed,AC,TV,WiFi", IsAvailable = true };

            // --- Rooms for Seaside Resort ---
            var room4 = new Room { Id = 4, HotelId = 2, Hotel = seasideResort, RoomNumber = "A01", RoomType = "Beach Villa", Description = "Private beach villa with ocean view", PricePerNight = 800, MaxOccupancy = 4, ImageUrl = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=600", Amenities = "King Bed,Private Pool,Ocean View,AC,TV,Kitchen", IsAvailable = true };
            var room5 = new Room { Id = 5, HotelId = 2, Hotel = seasideResort, RoomNumber = "B02", RoomType = "Deluxe", Description = "Sea-facing deluxe room", PricePerNight = 300, MaxOccupancy = 2, ImageUrl = "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=600", Amenities = "Queen Bed,Sea View,AC,TV,Balcony", IsAvailable = true };

            // --- Rooms for City Inn ---
            var room6 = new Room { Id = 6, HotelId = 3, Hotel = cityInn, RoomNumber = "301", RoomType = "Standard", Description = "Clean standard business room", PricePerNight = 90, MaxOccupancy = 2, ImageUrl = "https://images.unsplash.com/photo-1574643156929-51fa098b0394?w=600", Amenities = "Twin Beds,AC,TV,WiFi,Work Desk", IsAvailable = true };
            var room7 = new Room { Id = 7, HotelId = 3, Hotel = cityInn, RoomNumber = "302", RoomType = "Deluxe", Description = "Upgraded deluxe business room", PricePerNight = 150, MaxOccupancy = 2, ImageUrl = "https://images.unsplash.com/photo-1595576508898-0ad5c879a061?w=600", Amenities = "King Bed,AC,TV,WiFi,Work Desk,Lounge Access", IsAvailable = true };

            // Link rooms to hotels
            grandHotel.Rooms.AddRange(new[] { room1, room2, room3 });
            seasideResort.Rooms.AddRange(new[] { room4, room5 });
            cityInn.Rooms.AddRange(new[] { room6, room7 });

            Hotels.AddRange(new[] { grandHotel, seasideResort, cityInn });
            Rooms.AddRange(new[] { room1, room2, room3, room4, room5, room6, room7 });

            // --- Admin User (password: Admin@123) ---
            var adminUser = new User
            {
                Id = 1,
                Name = "Admin",
                Email = "admin@hotel.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Phone = "+971-50-000-0000",
                Role = "Admin",
                LoyaltyPoints = 0,
                CreatedAt = DateTime.UtcNow.AddYears(-1)
            };

            // --- Sample Customer (password: Customer@123) ---
            var customer = new User
            {
                Id = 2,
                Name = "John Doe",
                Email = "john@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123"),
                Phone = "+971-50-111-2222",
                Role = "Customer",
                LoyaltyPoints = 150,
                CreatedAt = DateTime.UtcNow.AddMonths(-3)
            };

            adminUser.Bookings = new List<Booking>();
            customer.Bookings = new List<Booking>();

            Users.AddRange(new[] { adminUser, customer });
        }
    }
}
