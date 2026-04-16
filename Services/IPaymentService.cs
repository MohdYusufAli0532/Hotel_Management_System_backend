using HotelManagement.API.DTOs;

namespace HotelManagement.API.Services
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> ProcessPaymentAsync(CreatePaymentDto dto);
        Task<PaymentResponseDto?> GetPaymentByBookingIdAsync(int bookingId);
    }
}
