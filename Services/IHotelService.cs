using HotelManagement.API.DTOs;

namespace HotelManagement.API.Services
{
    public interface IHotelService
    {
        Task<HotelListResponseDto> SearchHotelsAsync(HotelSearchDto searchDto);
        Task<HotelResponseDto> GetHotelByIdAsync(int id);
        Task<HotelResponseDto> CreateHotelAsync(CreateHotelDto dto);
        Task<HotelResponseDto> UpdateHotelAsync(int id, UpdateHotelDto dto);
        Task<bool> DeleteHotelAsync(int id);
    }
}
