using AutoMapper;
using HotelAPI.Data;
using HotelAPI.DTOs;
using HotelAPI.Entity;
using HotelAPI.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace HotelAPI.Services
{
		public class HotelService(HotelDBContext context, IMapper mapper) : IHotelService
		{
			public async Task<IEnumerable<HotelDto>> GetAllHotelsAsync()
			{
				var hotels = await context.Hotels
										.Include(h => h.Country)
										.AsNoTracking()
										.ToListAsync();

				var hotelsToReturn =  mapper.Map<IEnumerable<HotelDto>>(hotels);

				return hotelsToReturn;
			}

			public async Task<HotelDto?> GetHotelByIdAsync(int id)
			{
				var hotel = await context.Hotels
										.Include(h => h.Country)
										.AsNoTracking()
										.FirstOrDefaultAsync(h => h.Id == id);

				if (hotel is null)
				{
				return null;
				}

				var hotelToReturn =  mapper.Map<HotelDto>(hotel);

				return hotelToReturn;
			}

			public async Task<IEnumerable<HotelDto>> GetHotelsByCountryIdAsync(int countryId)
			{
				var hotels = await context.Hotels
										.Include(h => h.Country)
										.Where(h => h.CountryId == countryId)
										.AsNoTracking()
										.ToListAsync();

				var hotelsToReturn =  mapper.Map<IEnumerable<HotelDto>>(hotels);

				return hotelsToReturn;
			}

			public async Task<HotelDto> CreateHotelAsync(CreateHotelDto createHotelDto)
			{
				var hotelEntity = mapper.Map<Hotel>(createHotelDto);

				await context.Hotels.AddAsync(hotelEntity);
				await context.SaveChangesAsync();

				// Explicitly load Country details for response mapping if needed
				await context.Entry(hotelEntity).Reference(h => h.Country).LoadAsync();

				var hotelToReturn =  mapper.Map<HotelDto>(hotelEntity);

				return hotelToReturn;
			}

			public async Task<bool> UpdateHotelAsync(int id, UpdateHotelDto updateHotelDto)
			{
				if (id != updateHotelDto.Id)
				{
					return false;
				}

				var hotelEntity = await context.Hotels.FindAsync(id);
				if (hotelEntity is null) 
				{
					return false;
				}

				mapper.Map(updateHotelDto, hotelEntity);

				context.Hotels.Update(hotelEntity);
				await context.SaveChangesAsync();

				return true;
			}

			public async Task<bool> DeleteHotelAsync(int id)
			{
				var hotelEntity = await context.Hotels.FindAsync(id);
				if (hotelEntity is null) 
				{
					return false;
				}

				context.Hotels.Remove(hotelEntity);
				await context.SaveChangesAsync();

				return true;
			}
		}
}
