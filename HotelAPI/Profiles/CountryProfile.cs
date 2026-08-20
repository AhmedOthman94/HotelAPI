using AutoMapper;
using HotelAPI.DTOs;
using HotelAPI.Entity;

namespace HotelAPI.Profiles
{
	public class CountryProfile : Profile
	{
		public CountryProfile()
		{
			CreateMap<Country, CountryDto>();

			CreateMap<CreateCountryDto, Country>();

			CreateMap<UpdateCountryDto, Country>();
		}
	}
}
