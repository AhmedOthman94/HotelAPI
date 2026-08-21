using HotelAPI.DTOs;
using HotelAPI.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{
	[Route("api/hotels")]
	[ApiController]
	public class HotelsController(IHotelService service) : ControllerBase
	{
		[HttpGet]
		[ProducesResponseType(typeof(ApiResponse<IEnumerable<HotelDto>>), StatusCodes.Status200OK)]
		public async Task<ActionResult<ApiResponse<IEnumerable<HotelDto>>>> GetAllHotels()
		{
			var hotels = await service.GetAllHotelsAsync();

			var response = ApiResponse<IEnumerable<HotelDto>>
				.Ok(hotels, "Hotels retrieved successfully.");

			return Ok(response);
		}

		[HttpGet("{id:int}", Name = "GetHotelById")]
		[ProducesResponseType(typeof(ApiResponse<HotelDto>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ApiResponse<HotelDto>>> GetHotelById(int id)
		{
			var hotel = await service.GetHotelByIdAsync(id);
			if (hotel is null)
			{
				return NotFound(ApiResponse<object>
					.NotFound($"Hotel with ID: {id} was not found."));
			}

			var response = ApiResponse<HotelDto>
				.Ok(hotel, "Hotel retrieved successfully.");

			return Ok(response);
		}

		[HttpGet("country/{countryId:int}")]
		[ProducesResponseType(typeof(ApiResponse<IEnumerable<HotelDto>>), StatusCodes.Status200OK)]
		public async Task<ActionResult<ApiResponse<IEnumerable<HotelDto>>>> GetHotelsByCountryId(int countryId)
		{
			var hotels = await service.GetHotelsByCountryIdAsync(countryId);

			var response = ApiResponse<IEnumerable<HotelDto>>
				.Ok(hotels, $"Hotels for country ID: {countryId} retrieved successfully.");

			return Ok(response);
		}

		[HttpPost]
		[ProducesResponseType(typeof(ApiResponse<HotelDto>), StatusCodes.Status201Created)]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<ApiResponse<HotelDto>>> CreateHotel(
							[FromBody] CreateHotelDto createHotelDto
		)
		{
			var hotel = await service.CreateHotelAsync(createHotelDto);
			if (hotel is null)
			{
				return BadRequest(ApiResponse<object>
					.BadRequest("Valid hotel data required."));
			}

			var response = ApiResponse<HotelDto>
				.CreatedAt(hotel, "Hotel created successfully.");

			return CreatedAtAction(
				nameof(GetHotelById),
				new { id = hotel.Id },
				response
			);
		}

		[HttpPut("{id:int}")]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
		public async Task<IActionResult> UpdateHotel(int id,
							[FromBody] UpdateHotelDto updateHotelDto
		)
		{
			if (id != updateHotelDto.Id)
			{
				return BadRequest(ApiResponse<object>
					.BadRequest("Mismatch ID."));
			}

			var isUpdated = await service.UpdateHotelAsync(id, updateHotelDto);
			if (!isUpdated)
			{
				return NotFound(ApiResponse<object>
					.NotFound($"Hotel with ID: {id} was not found."));
			}

			return Ok(ApiResponse<object>
				.NoContent("Hotel updated successfully."));
		}

		[HttpDelete("{id:int}")]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
		public async Task<IActionResult> DeleteHotel(int id)
		{
			var isDeleted = await service.DeleteHotelAsync(id);
			if (!isDeleted)
			{
				return NotFound(ApiResponse<object>
					.NotFound($"Hotel with ID: {id} was not found."));
			}

			return Ok(ApiResponse<object>
				.NoContent("Hotel deleted successfully."));
		}
	}
}