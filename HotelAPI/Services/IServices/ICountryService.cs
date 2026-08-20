using HotelAPI.DTOs;

namespace HotelAPI.Services.IServices
{
	public interface ICountryService
	{
		Task<IEnumerable<CountryDto>> GetAllCountriesAsync();
		Task<CountryDto?> GetCountryByIdAsync(int id);
		Task<CountryDto> CreateCountryAsync(CreateCountryDto createCountryDto);
		Task<bool> UpdateCountryAsync(int id, UpdateCountryDto updateCountryDto);
		Task<bool> DeleteCountryAsync(int id);
	}
}
