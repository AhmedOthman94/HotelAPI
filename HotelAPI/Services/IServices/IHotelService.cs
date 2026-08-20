using HotelAPI.DTOs;

namespace HotelAPI.Services.IServices
{
	public interface IHotelService
	{
		Task<IEnumerable<HotelDto>> GetAllHotelsAsync();
		Task<HotelDto?> GetHotelByIdAsync(int id);
		Task<IEnumerable<HotelDto>> GetHotelsByCountryIdAsync(int countryId);
		Task<HotelDto> CreateHotelAsync(CreateHotelDto createHotelDto);
		Task<bool> UpdateHotelAsync(int id, UpdateHotelDto updateHotelDto);
		Task<bool> DeleteHotelAsync(int id);
	}
}
