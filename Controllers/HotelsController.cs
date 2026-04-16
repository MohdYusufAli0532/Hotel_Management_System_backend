using HotelManagement.API.DTOs;
using HotelManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelService _hotelService;

        public HotelsController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        /// <summary>Search / list hotels with optional filters and pagination.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(HotelListResponseDto), 200)]
        public async Task<IActionResult> Search([FromQuery] HotelSearchDto search)
        {
            var result = await _hotelService.SearchHotelsAsync(search);
            return Ok(result);
        }

        /// <summary>Get a single hotel by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(HotelResponseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var hotel = await _hotelService.GetHotelByIdAsync(id);
            if (hotel is null) return NotFound(new { message = $"Hotel {id} not found." });
            return Ok(hotel);
        }

        /// <summary>Create a new hotel. Admin only.</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(HotelResponseDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CreateHotelDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var hotel = await _hotelService.CreateHotelAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = hotel.Id }, hotel);
        }

        /// <summary>Update an existing hotel. Admin only.</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(HotelResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateHotelDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var hotel = await _hotelService.UpdateHotelAsync(id, dto);
            if (hotel is null) return NotFound(new { message = $"Hotel {id} not found." });
            return Ok(hotel);
        }

        /// <summary>Delete a hotel. Admin only.</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _hotelService.DeleteHotelAsync(id);
            if (!deleted) return NotFound(new { message = $"Hotel {id} not found." });
            return NoContent();
        }
    }
}
