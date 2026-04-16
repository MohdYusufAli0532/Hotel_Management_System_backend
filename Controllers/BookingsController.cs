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
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        private int GetUserId()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out var id) ? id : 0;
        }

        /// <summary>Create a new booking for the authenticated user.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(BookingResponseDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CreateBookingDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetUserId();
            if (userId == 0) return Unauthorized(new { message = "Invalid token." });

            var booking = await _bookingService.CreateBookingAsync(userId, dto);
            return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
        }

        /// <summary>Get all bookings for the authenticated user.</summary>
        [HttpGet("my")]
        [ProducesResponseType(typeof(BookingListDto), 200)]
        public async Task<IActionResult> MyBookings()
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized(new { message = "Invalid token." });

            var result = await _bookingService.GetBookingsByUserIdAsync(userId);
            return Ok(result);
        }

        /// <summary>Get a specific booking by ID for the authenticated user.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(BookingResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized(new { message = "Invalid token." });

            var booking = await _bookingService.GetBookingByIdAsync(id, userId);
            if (booking is null) return NotFound(new { message = $"Booking {id} not found." });
            return Ok(booking);
        }

        /// <summary>Look up a booking by its reservation number.</summary>
        [HttpGet("reservation/{reservationNumber}")]
        [ProducesResponseType(typeof(BookingResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetByReservation(string reservationNumber)
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized(new { message = "Invalid token." });

            var booking = await _bookingService.GetBookingByReservationNumberAsync(reservationNumber, userId);
            if (booking is null) return NotFound(new { message = $"Reservation '{reservationNumber}' not found." });
            return Ok(booking);
        }

        /// <summary>Cancel an existing booking.</summary>
        [HttpPost("{id:int}/cancel")]
        [ProducesResponseType(typeof(BookingResponseDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized(new { message = "Invalid token." });

            var booking = await _bookingService.CancelBookingAsync(id, userId);
            if (booking is null) return NotFound(new { message = $"Booking {id} not found or cannot be cancelled." });
            return Ok(booking);
        }
    }
}
