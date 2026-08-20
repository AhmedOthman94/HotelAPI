using AutoMapper;
using HotelAPI.Data;
using HotelAPI.DTOs;
using HotelAPI.Entity;
using HotelAPI.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace HotelAPI.Services
{
	public class CountryService(HotelDBContext context,
						IMapper mapper
	) 
	: ICountryService
	{
		public async Task<CountryDto> CreateCountryAsync(CreateCountryDto createCountryDto)
		{
			var countryEntity = mapper.Map<Country>(createCountryDto);
			await context.Countries.AddAsync(countryEntity);
			await context.SaveChangesAsync();

			var countryToReturn = mapper.Map<CountryDto>(countryEntity);

			return countryToReturn;
		}

		public async Task<bool> DeleteCountryAsync(int id)
		{
			var countryEntity = await context.Countries
										.FindAsync(id);
			if (countryEntity is null)
			{
				return false;
			}

			context.Countries.Remove(countryEntity);
			await context.SaveChangesAsync();

			return true;
		}

		public async Task<IEnumerable<CountryDto>> GetAllCountriesAsync()
		{
			var countries = await context.Countries
										.Include(c => c.Hotels)
										.AsNoTracking()
										.ToListAsync();

			var countriesToreturn = mapper.Map<IEnumerable<CountryDto>>(countries);

			return countriesToreturn;
		}

		public async Task<CountryDto?> GetCountryByIdAsync(int id)
		{
			var country = await context.Countries
									.Include(c => c.Hotels)
									.AsNoTracking()
									.FirstOrDefaultAsync(c => c.Id == id);

			if (country is null) 
			{ 
				return null; 
			}

			var countryToreturn = mapper.Map<CountryDto>(country);

			return countryToreturn;
		}

		public async Task<bool> UpdateCountryAsync(int id, UpdateCountryDto updateCountryDto)
		{
			if (id != updateCountryDto.Id) { return false; }

			var countryEntity = await context.Countries
										.FindAsync(id);

			if (countryEntity is null) 
			{ 
				return false; 
			}

			mapper.Map(updateCountryDto, countryEntity);

			context.Countries.Update(countryEntity);
			await context.SaveChangesAsync();

			return true;
		}
	}
}
