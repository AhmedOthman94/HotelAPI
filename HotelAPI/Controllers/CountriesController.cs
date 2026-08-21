using HotelAPI.DTOs;
using HotelAPI.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{
	[Route("api/countries")]
	[ApiController]
	public class CountriesController(ICountryService service) : ControllerBase
	{
		[HttpGet]
		[ProducesResponseType(typeof(ApiResponse<IEnumerable<CountryDto>>), StatusCodes.Status200OK)]
		public async Task<ActionResult<ApiResponse<IEnumerable<CountryDto>>>> GetAllCountries()
		{
			var countries = await service.GetAllCountriesAsync();

			var countriesToReturn = ApiResponse<IEnumerable<CountryDto>>
					.Ok(countries, "Countries retrieved successfully.");

			return Ok(countriesToReturn);
		}

		[HttpGet("{id:int}", Name = "GetCountryById")]
		[ProducesResponseType(typeof(ApiResponse<CountryDto>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
		public async Task<ActionResult<ApiResponse<CountryDto>>> GetCountryById(int id)
		{
			var country = await service.GetCountryByIdAsync(id);
			if (country is null)
			{
				return NotFound(ApiResponse<object>
									.NotFound($"Country with ID: {id} was not found."));
			}

			var countryToReturn = ApiResponse<CountryDto>
									.Ok(country, "Country retrieved successfully.");

			return Ok(countryToReturn);
		}

		[HttpPost]
		[ProducesResponseType(typeof(ApiResponse<CountryDto>), StatusCodes.Status201Created)]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<ApiResponse<CountryDto>>> CreateCountry(
							[FromBody] CreateCountryDto createCountryDto
		)
		{
			var country = await service.CreateCountryAsync(createCountryDto);
			if (country is null)
			{
				return BadRequest(ApiResponse<object>
									.BadRequest("Valid data required."));
			}

			var countryToReturn = ApiResponse<CountryDto>
									.CreatedAt(country, "Country created successfully.");

			return CreatedAtAction(nameof(GetCountryById),
							new { id = country.Id },
							countryToReturn
			);
		}

		[HttpPut("{id:int}")]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)] 
		public async Task<IActionResult> UpdateCountry(int id,
							[FromBody] UpdateCountryDto updateCountryDto
		)
		{
			if (id != updateCountryDto.Id)
			{
				return BadRequest(ApiResponse<object>
									.BadRequest("Mismatch ID."));
			}
			var isUpdated = await service.UpdateCountryAsync(id, updateCountryDto);
			if (!isUpdated)
			{
				return NotFound(ApiResponse<object>
									.NotFound($"Country with ID: {id} was not found."));
			}

			return Ok(ApiResponse<object>
									.NoContent("Country updated successfully."));
		}

		[HttpDelete("{id:int}")]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
		[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
		public async Task<IActionResult> DeleteCountry(int id)
		{
			var isDeleted = await service.DeleteCountryAsync(id);
			if (!isDeleted)
			{
				return NotFound(ApiResponse<object>
									.NotFound($"Country with ID: {id} was not found."));
			}

			return Ok(ApiResponse<object>
									.NoContent("Country deleted successfully."));
		}
	}
}