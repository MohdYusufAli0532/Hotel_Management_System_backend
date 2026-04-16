using HotelManagement.API.Data;
using HotelManagement.API.DTOs;
using HotelManagement.API.Models;

namespace HotelManagement.API.Services
{
    public class RoomService : IRoomService
    {
        private readonly InMemoryDataStore _store;

        public RoomService(InMemoryDataStore store)
        {
            _store = store;
        }

        public Task<List<RoomResponseDto>> GetRoomsByHotelIdAsync(int hotelId)
        {
            var hotel = _store.Hotels.FirstOrDefault(h => h.Id == hotelId)
                ?? throw new KeyNotFoundException($"Hotel with ID {hotelId} not found.");

            var rooms = _store.Rooms
                .Where(r => r.HotelId == hotelId)
                .Select(r => MapToDto(r, hotel.Name))
                .ToList();

            return Task.FromResult(rooms);
        }

        public Task<RoomResponseDto> GetRoomByIdAsync(int id)
        {
            var room = _store.Rooms.FirstOrDefault(r => r.Id == id)
                ?? throw new KeyNotFoundException($"Room with ID {id} not found.");

            var hotelName = _store.Hotels.FirstOrDefault(h => h.Id == room.HotelId)?.Name ?? "";
            return Task.FromResult(MapToDto(room, hotelName));
        }

        public Task<RoomAvailabilityDto> CheckAvailabilityAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var room = _store.Rooms.FirstOrDefault(r => r.Id == roomId)
                ?? throw new KeyNotFoundException($"Room with ID {roomId} not found.");

            var roomBookings = _store.Bookings.Where(b => b.RoomId == roomId).ToList();

            var conflicting = roomBookings
                .Where(b => b.BookingStatus != "Cancelled" &&
                            b.CheckInDate < checkOut &&
                            b.CheckOutDate > checkIn)
                .ToList();

            var bookedDates = roomBookings
                .Where(b => b.BookingStatus != "Cancelled")
                .Select(b => new DateRangeDto { CheckIn = b.CheckInDate, CheckOut = b.CheckOutDate })
                .ToList();

            return Task.FromResult(new RoomAvailabilityDto
            {
                RoomId       = room.Id,
                RoomNumber   = room.RoomNumber,
                RoomType     = room.RoomType,
                PricePerNight= room.PricePerNight,
                IsAvailable  = !conflicting.Any(),
                BookedDates  = bookedDates
            });
        }

        public Task<RoomResponseDto> CreateRoomAsync(CreateRoomDto dto)
        {
            var hotel = _store.Hotels.FirstOrDefault(h => h.Id == dto.HotelId)
                ?? throw new KeyNotFoundException($"Hotel with ID {dto.HotelId} not found.");

            var room = new Room
            {
                Id           = _store.NextRoomId(),
                HotelId      = dto.HotelId,
                Hotel        = hotel,
                RoomNumber   = dto.RoomNumber,
                RoomType     = dto.RoomType,
                Description  = dto.Description,
                PricePerNight= dto.PricePerNight,
                MaxOccupancy = dto.MaxOccupancy,
                ImageUrl     = dto.ImageUrl,
                Amenities    = dto.Amenities,
                IsAvailable  = true,
                Bookings     = new List<Booking>()
            };

            _store.Rooms.Add(room);
            hotel.Rooms.Add(room);

            return Task.FromResult(MapToDto(room, hotel.Name));
        }

        public Task<bool> DeleteRoomAsync(int id)
        {
            var room = _store.Rooms.FirstOrDefault(r => r.Id == id);
            if (room == null) return Task.FromResult(false);
            _store.Rooms.Remove(room);
            var hotel = _store.Hotels.FirstOrDefault(h => h.Id == room.HotelId);
            hotel?.Rooms.Remove(room);
            return Task.FromResult(true);
        }

        private static RoomResponseDto MapToDto(Room r, string hotelName) => new()
        {
            Id           = r.Id,
            HotelId      = r.HotelId,
            HotelName    = hotelName,
            RoomNumber   = r.RoomNumber,
            RoomType     = r.RoomType,
            Description  = r.Description,
            PricePerNight= r.PricePerNight,
            MaxOccupancy = r.MaxOccupancy,
            ImageUrl     = r.ImageUrl,
            Amenities    = r.Amenities,
            IsAvailable  = r.IsAvailable
        };
    }
}
