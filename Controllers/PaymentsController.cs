using HotelManagement.API.DTOs;
using HotelManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        /// <summary>Process a payment for a booking.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(PaymentResponseDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ProcessPayment([FromBody] CreatePaymentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var payment = await _paymentService.ProcessPaymentAsync(dto);
            return CreatedAtAction(nameof(GetByBooking), new { bookingId = dto.BookingId }, payment);
        }

        /// <summary>Get payment details for a specific booking.</summary>
        [HttpGet("booking/{bookingId:int}")]
        [ProducesResponseType(typeof(PaymentResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetByBooking(int bookingId)
        {
            var payment = await _paymentService.GetPaymentByBookingIdAsync(bookingId);
            if (payment is null) return NotFound(new { message = $"No payment found for booking {bookingId}." });
            return Ok(payment);
        }
    }
}
