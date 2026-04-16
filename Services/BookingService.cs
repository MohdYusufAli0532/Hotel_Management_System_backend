using HotelManagement.API.Data;
using HotelManagement.API.DTOs;
using HotelManagement.API.Models;

namespace HotelManagement.API.Services
{
    public class BookingService : IBookingService
    {
        private readonly InMemoryDataStore _store;

        public BookingService(InMemoryDataStore store)
        {
            _store = store;
        }

        public Task<BookingResponseDto> CreateBookingAsync(int userId, CreateBookingDto dto)
        {
            if (dto.CheckInDate >= dto.CheckOutDate)
                throw new ArgumentException("Check-out date must be after check-in date.");

            if (dto.CheckInDate.Date < DateTime.UtcNow.Date)
                throw new ArgumentException("Check-in date cannot be in the past.");

            var room = _store.Rooms.FirstOrDefault(r => r.Id == dto.RoomId)
                ?? throw new KeyNotFoundException($"Room with ID {dto.RoomId} not found.");

            var hotel = _store.Hotels.FirstOrDefault(h => h.Id == room.HotelId);

            var hasConflict = _store.Bookings.Any(b =>
                b.RoomId == dto.RoomId &&
                b.BookingStatus != "Cancelled" &&
                b.CheckInDate < dto.CheckOutDate &&
                b.CheckOutDate > dto.CheckInDate);

            if (hasConflict)
                throw new InvalidOperationException("Room is not available for the selected dates.");

            if (dto.GuestCount > room.MaxOccupancy)
                throw new ArgumentException($"Guest count exceeds room capacity of {room.MaxOccupancy}.");

            var nights = (dto.CheckOutDate - dto.CheckInDate).Days;
            var totalAmount = room.PricePerNight * nights;

            var booking = new Booking
            {
                Id                = _store.NextBookingId(),
                ReservationNumber = $"HB-{DateTime.UtcNow:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}",
                UserId            = userId,
                RoomId            = dto.RoomId,
                Room              = room,
                CheckInDate       = dto.CheckInDate,
                CheckOutDate      = dto.CheckOutDate,
                GuestCount        = dto.GuestCount,
                GuestName         = dto.GuestName,
                GuestEmail        = dto.GuestEmail,
                GuestPhone        = dto.GuestPhone,
                SpecialRequests   = dto.SpecialRequests,
                TotalAmount       = totalAmount,
                BookingStatus     = "Confirmed",
                CreatedAt         = DateTime.UtcNow
            };

            _store.Bookings.Add(booking);
            room.Bookings.Add(booking);

            // Award loyalty points
            var user = _store.Users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
                user.LoyaltyPoints += (int)(totalAmount / 10);

            var userName = user?.Name ?? "";
            return Task.FromResult(MapToDto(booking, room, hotel, userName));
        }

        public Task<BookingListDto> GetBookingsByUserIdAsync(int userId)
        {
            var bookings = _store.Bookings
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToList();

            var user = _store.Users.FirstOrDefault(u => u.Id == userId);
            var userName = user?.Name ?? "";

            var dtos = bookings.Select(b =>
            {
                var room = _store.Rooms.FirstOrDefault(r => r.Id == b.RoomId);
                var hotel = room != null ? _store.Hotels.FirstOrDefault(h => h.Id == room.HotelId) : null;
                var payment = _store.Payments.FirstOrDefault(p => p.BookingId == b.Id);
                var dto = MapToDto(b, room!, hotel, userName);
                dto.Payment = payment != null ? MapPaymentDto(payment) : null;
                return dto;
            }).ToList();

            return Task.FromResult(new BookingListDto { Bookings = dtos, TotalCount = dtos.Count });
        }

        public Task<BookingResponseDto> GetBookingByReservationNumberAsync(string reservationNumber, int userId)
        {
            var booking = _store.Bookings.FirstOrDefault(b =>
                b.ReservationNumber == reservationNumber && b.UserId == userId)
                ?? throw new KeyNotFoundException("Booking not found.");

            return Task.FromResult(BuildSingleDto(booking));
        }

        public Task<BookingResponseDto> GetBookingByIdAsync(int bookingId, int userId)
        {
            var booking = _store.Bookings.FirstOrDefault(b => b.Id == bookingId && b.UserId == userId)
                ?? throw new KeyNotFoundException("Booking not found.");

            return Task.FromResult(BuildSingleDto(booking));
        }

        public Task<BookingResponseDto> CancelBookingAsync(int bookingId, int userId)
        {
            var booking = _store.Bookings.FirstOrDefault(b => b.Id == bookingId && b.UserId == userId)
                ?? throw new KeyNotFoundException("Booking not found.");

            if (booking.BookingStatus == "Cancelled")
                throw new InvalidOperationException("Booking is already cancelled.");

            if (booking.CheckInDate.Date <= DateTime.UtcNow.Date)
                throw new InvalidOperationException("Cannot cancel a booking that has already started or passed.");

            booking.BookingStatus = "Cancelled";
            return Task.FromResult(BuildSingleDto(booking));
        }

        private BookingResponseDto BuildSingleDto(Booking booking)
        {
            var room = _store.Rooms.FirstOrDefault(r => r.Id == booking.RoomId);
            var hotel = room != null ? _store.Hotels.FirstOrDefault(h => h.Id == room.HotelId) : null;
            var user = _store.Users.FirstOrDefault(u => u.Id == booking.UserId);
            var payment = _store.Payments.FirstOrDefault(p => p.BookingId == booking.Id);

            var dto = MapToDto(booking, room!, hotel, user?.Name ?? "");
            dto.Payment = payment != null ? MapPaymentDto(payment) : null;
            return dto;
        }

        private static BookingResponseDto MapToDto(Booking b, Room room, Hotel? hotel, string userName) => new()
        {
            Id                = b.Id,
            ReservationNumber = b.ReservationNumber,
            UserId            = b.UserId,
            UserName          = userName,
            RoomId            = b.RoomId,
            RoomNumber        = room?.RoomNumber ?? "",
            RoomType          = room?.RoomType ?? "",
            HotelName         = hotel?.Name ?? "",
            HotelLocation     = hotel?.Location ?? "",
            CheckInDate       = b.CheckInDate,
            CheckOutDate      = b.CheckOutDate,
            GuestCount        = b.GuestCount,
            GuestName         = b.GuestName,
            GuestEmail        = b.GuestEmail,
            GuestPhone        = b.GuestPhone,
            SpecialRequests   = b.SpecialRequests,
            TotalAmount       = b.TotalAmount,
            BookingStatus     = b.BookingStatus,
            CreatedAt         = b.CreatedAt,
            NightsCount       = (b.CheckOutDate - b.CheckInDate).Days,
            PricePerNight     = room?.PricePerNight ?? 0
        };

        private static PaymentResponseDto MapPaymentDto(Payment p) => new()
        {
            Id            = p.Id,
            BookingId     = p.BookingId,
            Amount        = p.Amount,
            PaymentMethod = p.PaymentMethod,
            PaymentStatus = p.PaymentStatus,
            PaymentDate   = p.PaymentDate,
            TransactionId = p.TransactionId
        };
    }
}
