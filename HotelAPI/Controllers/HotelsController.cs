using HotelAPI.DTOs;
using HotelAPI.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{
	[Route("api/hotels")]
	[ApiController]
	public class HotelsController (IHotelService service)
	: ControllerBase
	{
		[HttpGet]
		[ProducesResponseType(typeof(IEnumerable<HotelDto>), StatusCodes.Status200OK)]
		public async Task<ActionResult<IEnumerable<HotelDto>>> GetAllHotels()
		{
			var hotels = await service.GetAllHotelsAsync();

			return Ok(hotels);
		}

		[HttpGet("{id:int}", Name = "GetHotelById")]
		[ProducesResponseType(typeof(HotelDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<HotelDto>> GetHotelById(int id)
		{
			var hotel = await service.GetHotelByIdAsync(id);
			if (hotel is null)
			{
				return NotFound();
			}

			return Ok(hotel);
		}

		[HttpGet("country/{countryId:int}")]
		[ProducesResponseType(typeof(IEnumerable<HotelDto>), StatusCodes.Status200OK)]
		public async Task<ActionResult<IEnumerable<HotelDto>>> GetHotelsByCountryId(int countryId)
		{
			var hotels = await service.GetHotelsByCountryIdAsync(countryId);

			return Ok(hotels);
		}

		[HttpPost]
		[ProducesResponseType(typeof(HotelDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<HotelDto>> CreateHotel(
							[FromBody] CreateHotelDto createHotelDto
		)
		{
			var hotel = await service.CreateHotelAsync(createHotelDto);
			if (hotel is null)
			{
				return BadRequest();
			}

			return CreatedAtAction(nameof(GetHotelById),
							new { id = hotel.Id },
							hotel
			);
		}

		[HttpPut("{id:int}")]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public async Task<IActionResult> UpdateHotel(int id,
							[FromBody] UpdateHotelDto updateHotelDto
		)
		{
			if (id != updateHotelDto.Id) 
			{ 
				return BadRequest("Mismatch ID."); 
			}

			var isUpdated = await service.UpdateHotelAsync(id, updateHotelDto);
			if (!isUpdated)
			{
				return NotFound();
			}

			return NoContent();
		}

		[HttpDelete("{id:int}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> DeleteHotel(int id)
		{
			var isDeleted = await service.DeleteHotelAsync(id);
			if (!isDeleted)
			{
				return NotFound();
			}

			return NoContent();
		}
	}
}
