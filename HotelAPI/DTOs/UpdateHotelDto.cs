using System.ComponentModel.DataAnnotations;

namespace HotelAPI.DTOs
{
	public class UpdateHotelDto
	{
		[Required(ErrorMessage = "Hotel ID is required for updates.")]
		public int Id { get; set; }
		[Required(ErrorMessage = "Hotel name is required.")]
		[StringLength(100, MinimumLength = 3, ErrorMessage = "Hotel name must be between 3 and 100 characters.")]
		public string Name { get; set; } = string.Empty;
		[Required(ErrorMessage = "Hotel address is required.")]
		[StringLength(250, MinimumLength = 5, ErrorMessage = "Hotel address must be between 5 and 250 characters.")]
		public string Address { get; set; } = string.Empty;
		[Range(1.0, 5.0, ErrorMessage = "Rating must be between 1.0 and 5.0")]
		public double Rating { get; set; }
		[Required(ErrorMessage = "Country ID is required.")]
		[Range(1, int.MaxValue, ErrorMessage = "Please select a valid Country ID.")]
		public int CountryId { get; set; }
	}
}
