using HotelAPI.DTOs;
using HotelAPI.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{
	[Route("api/countries")]
	[ApiController]
	public class CountriesController (ICountryService service)
	: ControllerBase
	{
		[HttpGet]
		[ProducesResponseType(typeof(IEnumerable<CountryDto>), StatusCodes.Status200OK)]
		public async Task<ActionResult<IEnumerable<CountryDto>>> GetAllCountries()
		{
			var countries = await service.GetAllCountriesAsync();

			return Ok(countries);
		}

		[HttpGet("{id:int}", Name = "GetCountryById")]
		[ProducesResponseType(typeof(CountryDto), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult<CountryDto>> GetCountryById(int id)
		{
			var country = await service.GetCountryByIdAsync(id);
			if (country is null)
			{
				return NotFound();
			}

			return Ok(country);
		}

		[HttpPost]
		[ProducesResponseType(typeof(CountryDto), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		public async Task<ActionResult<CountryDto>> CreateCountry(
							[FromBody] CreateCountryDto createCountryDto
		)
		{
			var country = await service.CreateCountryAsync(createCountryDto);
			if (country is null)
			{
				return BadRequest();
			}

			return CreatedAtAction(nameof(GetCountryById),
							new {id = country.Id},
							country
			);
		}

		[HttpPut("{id:int}")]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		public async Task<IActionResult> UpdateCountry(int id,
							[FromBody] UpdateCountryDto updateCountryDto
		)
		{
			if (id != updateCountryDto.Id) { return BadRequest("Mismatch ID."); }
			var isUpdated = await service.UpdateCountryAsync(id, updateCountryDto);
			if (!isUpdated)
			{
				return NotFound();
			}

			return NoContent();
		}

		[HttpDelete("{id:int}")]
		[ProducesResponseType(StatusCodes.Status204NoContent)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<IActionResult> DeleteCountry(int id)
		{
			var isDeleted = await service.DeleteCountryAsync(id);
			if (!isDeleted)
			{
				return NotFound();
			}

			return NoContent();
		}
	}
}
