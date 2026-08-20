namespace HotelAPI.DTOs
{
	public class CountryDto
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string ShortName { get; set; } = string.Empty;

		public IList<HotelDto> Hotels { get; set; } = [];
	}
}
