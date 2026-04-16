using HotelManagement.API.DTOs;
using HotelManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        /// <summary>Get all rooms belonging to a hotel.</summary>
        [HttpGet("hotel/{hotelId:int}")]
        [ProducesResponseType(typeof(List<RoomResponseDto>), 200)]
        public async Task<IActionResult> GetByHotel(int hotelId)
        {
            var rooms = await _roomService.GetRoomsByHotelIdAsync(hotelId);
            return Ok(rooms);
        }

        /// <summary>Get a single room by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(RoomResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room is null) return NotFound(new { message = $"Room {id} not found." });
            return Ok(room);
        }

        /// <summary>Check room availability for given dates.</summary>
        [HttpGet("{id:int}/availability")]
        [ProducesResponseType(typeof(RoomAvailabilityDto), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CheckAvailability(int id, [FromQuery] DateTime checkIn, [FromQuery] DateTime checkOut)
        {
            if (checkIn >= checkOut)
                return BadRequest(new { message = "Check-out must be after check-in." });

            var result = await _roomService.CheckAvailabilityAsync(id, checkIn, checkOut);
            return Ok(result);
        }

        /// <summary>Create a new room. Admin only.</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(RoomResponseDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CreateRoomDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var room = await _roomService.CreateRoomAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
        }

        /// <summary>Delete a room. Admin only.</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _roomService.DeleteRoomAsync(id);
            if (!deleted) return NotFound(new { message = $"Room {id} not found." });
            return NoContent();
        }
    }
}
