using HotelManagement.API.Data;
using HotelManagement.API.DTOs;
using HotelManagement.API.Models;

namespace HotelManagement.API.Services
{
    public class HotelService : IHotelService
    {
        private readonly InMemoryDataStore _store;

        public HotelService(InMemoryDataStore store)
        {
            _store = store;
        }

        public Task<HotelListResponseDto> SearchHotelsAsync(HotelSearchDto searchDto)
        {
            var query = _store.Hotels.Where(h => h.IsActive).AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchDto.Location))
            {
                var loc = searchDto.Location.ToLower();
                query = query.Where(h =>
                    h.Location.ToLower().Contains(loc) ||
                    h.City.ToLower().Contains(loc) ||
                    h.Country.ToLower().Contains(loc) ||
                    h.Name.ToLower().Contains(loc));
            }

            if (searchDto.MinPrice.HasValue)
                query = query.Where(h => h.PriceRangeMin >= searchDto.MinPrice.Value);

            if (searchDto.MaxPrice.HasValue)
                query = query.Where(h => h.PriceRangeMax <= searchDto.MaxPrice.Value);

            if (!string.IsNullOrWhiteSpace(searchDto.RoomType))
                query = query.Where(h => h.Rooms.Any(r => r.RoomType.Equals(searchDto.RoomType, StringComparison.OrdinalIgnoreCase)));

            if (!string.IsNullOrWhiteSpace(searchDto.Amenities))
            {
                foreach (var amenity in searchDto.Amenities.Split(',').Select(a => a.Trim().ToLower()))
                    query = query.Where(h => h.Amenities.ToLower().Contains(amenity));
            }

            if (searchDto.Guests.HasValue && searchDto.Guests > 0)
                query = query.Where(h => h.Rooms.Any(r => r.MaxOccupancy >= searchDto.Guests.Value));

            query = searchDto.SortBy?.ToLower() switch
            {
                "price_asc"  => query.OrderBy(h => h.PriceRangeMin),
                "price_desc" => query.OrderByDescending(h => h.PriceRangeMin),
                "rating"     => query.OrderByDescending(h => h.Rating),
                "name"       => query.OrderBy(h => h.Name),
                _            => query.OrderByDescending(h => h.Rating)
            };

            var list = query.ToList();
            var totalCount = list.Count;
            var totalPages = (int)Math.Ceiling((double)totalCount / searchDto.PageSize);

            var paged = list
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .Select(MapToDto)
                .ToList();

            return Task.FromResult(new HotelListResponseDto
            {
                Hotels = paged,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize,
                TotalPages = totalPages
            });
        }

        public Task<HotelResponseDto> GetHotelByIdAsync(int id)
        {
            var hotel = _store.Hotels.FirstOrDefault(h => h.Id == id && h.IsActive)
                ?? throw new KeyNotFoundException($"Hotel with ID {id} not found.");
            return Task.FromResult(MapToDto(hotel));
        }

        public Task<HotelResponseDto> CreateHotelAsync(CreateHotelDto dto)
        {
            var hotel = new Hotel
            {
                Id = _store.NextHotelId(),
                Name = dto.Name,
                Location = dto.Location,
                City = dto.City,
                Country = dto.Country,
                Address = dto.Address,
                Description = dto.Description,
                Rating = dto.Rating,
                StarRating = dto.StarRating,
                ImageUrl = dto.ImageUrl,
                Amenities = dto.Amenities,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                PriceRangeMin = dto.PriceRangeMin,
                PriceRangeMax = dto.PriceRangeMax,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Rooms = new List<Room>()
            };

            _store.Hotels.Add(hotel);
            return Task.FromResult(MapToDto(hotel));
        }

        public Task<HotelResponseDto> UpdateHotelAsync(int id, UpdateHotelDto dto)
        {
            var hotel = _store.Hotels.FirstOrDefault(h => h.Id == id)
                ?? throw new KeyNotFoundException($"Hotel with ID {id} not found.");

            if (dto.Name       != null) hotel.Name       = dto.Name;
            if (dto.Location   != null) hotel.Location   = dto.Location;
            if (dto.City       != null) hotel.City       = dto.City;
            if (dto.Country    != null) hotel.Country    = dto.Country;
            if (dto.Address    != null) hotel.Address    = dto.Address;
            if (dto.Description!= null) hotel.Description= dto.Description;
            if (dto.Rating.HasValue)    hotel.Rating     = dto.Rating.Value;
            if (dto.StarRating.HasValue)hotel.StarRating = dto.StarRating.Value;
            if (dto.ImageUrl   != null) hotel.ImageUrl   = dto.ImageUrl;
            if (dto.Amenities  != null) hotel.Amenities  = dto.Amenities;
            if (dto.PhoneNumber!= null) hotel.PhoneNumber= dto.PhoneNumber;
            if (dto.Email      != null) hotel.Email      = dto.Email;
            if (dto.PriceRangeMin.HasValue) hotel.PriceRangeMin = dto.PriceRangeMin.Value;
            if (dto.PriceRangeMax.HasValue) hotel.PriceRangeMax = dto.PriceRangeMax.Value;
            if (dto.IsActive.HasValue)      hotel.IsActive      = dto.IsActive.Value;

            return Task.FromResult(MapToDto(hotel));
        }

        public Task<bool> DeleteHotelAsync(int id)
        {
            var hotel = _store.Hotels.FirstOrDefault(h => h.Id == id);
            if (hotel == null) return Task.FromResult(false);
            hotel.IsActive = false;
            return Task.FromResult(true);
        }

        private static HotelResponseDto MapToDto(Hotel h) => new()
        {
            Id            = h.Id,
            Name          = h.Name,
            Location      = h.Location,
            City          = h.City,
            Country       = h.Country,
            Address       = h.Address,
            Description   = h.Description,
            Rating        = h.Rating,
            StarRating    = h.StarRating,
            ImageUrl      = h.ImageUrl,
            Amenities     = h.Amenities,
            PriceRangeMin = h.PriceRangeMin,
            PriceRangeMax = h.PriceRangeMax,
            PhoneNumber   = h.PhoneNumber,
            Email         = h.Email,
            TotalRooms    = h.Rooms.Count,
            AvailableRooms= h.Rooms.Count(r => r.IsAvailable),
            Rooms         = h.Rooms.Select(r => new RoomResponseDto
            {
                Id           = r.Id,
                HotelId      = r.HotelId,
                HotelName    = h.Name,
                RoomNumber   = r.RoomNumber,
                RoomType     = r.RoomType,
                Description  = r.Description,
                PricePerNight= r.PricePerNight,
                MaxOccupancy = r.MaxOccupancy,
                ImageUrl     = r.ImageUrl,
                Amenities    = r.Amenities,
                IsAvailable  = r.IsAvailable
            }).ToList()
        };
    }
}
