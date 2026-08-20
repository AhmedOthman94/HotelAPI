using System.ComponentModel.DataAnnotations;

namespace HotelAPI.DTOs
{
	public class UpdateCountryDto
	{
		[Required(ErrorMessage = "Country ID is required for updates.")]
		public int Id { get; set; }
		[Required(ErrorMessage = "Country name is required.")]
		[StringLength(50, MinimumLength = 2, ErrorMessage = "Country name must be between 2 and 50 characters.")]
		public string Name { get; set; } = string.Empty;
		[Required(ErrorMessage = "Country short name is required.")]
		[StringLength(5, MinimumLength = 2, ErrorMessage = "Country short name must be between 2 and 5 characters.")]
		public string ShortName { get; set; } = string.Empty;
	}
}
