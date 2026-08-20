using AutoMapper;
using HotelAPI.DTOs;
using HotelAPI.Entity;

namespace HotelAPI.Profiles
{
	public class HotelProfile : Profile
	{
		public HotelProfile()
		{
			CreateMap<Hotel, HotelDto>();

			CreateMap<CreateHotelDto, Hotel>();

			CreateMap<UpdateHotelDto, Hotel>();
		}
	}
}
