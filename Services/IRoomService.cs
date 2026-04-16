using HotelManagement.API.DTOs;

namespace HotelManagement.API.Services
{
    public interface IRoomService
    {
        Task<List<RoomResponseDto>> GetRoomsByHotelIdAsync(int hotelId);
        Task<RoomResponseDto> GetRoomByIdAsync(int id);
        Task<RoomAvailabilityDto> CheckAvailabilityAsync(int roomId, DateTime checkIn, DateTime checkOut);
        Task<RoomResponseDto> CreateRoomAsync(CreateRoomDto dto);
        Task<bool> DeleteRoomAsync(int id);
    }
}
