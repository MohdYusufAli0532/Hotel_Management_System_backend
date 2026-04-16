using HotelManagement.API.Data;
using HotelManagement.API.DTOs;
using HotelManagement.API.Models;

namespace HotelManagement.API.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly InMemoryDataStore _store;

        public PaymentService(InMemoryDataStore store)
        {
            _store = store;
        }

        public Task<PaymentResponseDto> ProcessPaymentAsync(CreatePaymentDto dto)
        {
            var booking = _store.Bookings.FirstOrDefault(b => b.Id == dto.BookingId)
                ?? throw new KeyNotFoundException($"Booking with ID {dto.BookingId} not found.");

            if (_store.Payments.Any(p => p.BookingId == dto.BookingId))
                throw new InvalidOperationException("Payment already exists for this booking.");

            if (booking.BookingStatus == "Cancelled")
                throw new InvalidOperationException("Cannot process payment for a cancelled booking.");

            var payment = new Payment
            {
                Id            = _store.NextPaymentId(),
                BookingId     = dto.BookingId,
                Booking       = booking,
                Amount        = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = "Completed",
                PaymentDate   = DateTime.UtcNow,
                TransactionId = $"TXN-{DateTime.UtcNow:yyyyMMddHHmmss}-{new Random().Next(10000, 99999)}"
            };

            _store.Payments.Add(payment);
            booking.BookingStatus = "Paid";
            booking.Payment = payment;

            return Task.FromResult(MapToDto(payment));
        }

        public Task<PaymentResponseDto?> GetPaymentByBookingIdAsync(int bookingId)
        {
            var payment = _store.Payments.FirstOrDefault(p => p.BookingId == bookingId);
            return Task.FromResult(payment != null ? MapToDto(payment) : (PaymentResponseDto?)null);
        }

        private static PaymentResponseDto MapToDto(Payment p) => new()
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
