using HotelManagement.API.DTOs;

namespace HotelManagement.API.Services
{
    public interface IBookingService
    {
        Task<BookingResponseDto> CreateBookingAsync(int userId, CreateBookingDto dto);
        Task<BookingListDto> GetBookingsByUserIdAsync(int userId);
        Task<BookingResponseDto> GetBookingByReservationNumberAsync(string reservationNumber, int userId);
        Task<BookingResponseDto> CancelBookingAsync(int bookingId, int userId);
        Task<BookingResponseDto> GetBookingByIdAsync(int bookingId, int userId);
    }
}
