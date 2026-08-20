using HotelAPI.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HotelAPI.Data
{
	public class HotelDBContext (DbContextOptions<HotelDBContext> options) 
	: DbContext(options)
	{
		public DbSet<Country> Countries { get; set; }
		public DbSet<Hotel> Hotels { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Country>().HasData(
				new Country
				{
					Id = 1,
					Name = "Egypt",
					ShortName = "EG"
				},
				new Country
				{
					Id = 2,
					Name = "United Arab Emirates",
					ShortName = "UAE"
				},
				new Country
				{
					Id = 3,
					Name = "Saudi Arabia",
					ShortName = "KSA"
				}
			);

			modelBuilder.Entity<Hotel>().HasData(
				new Hotel
				{
					Id = 1,
					Name = "Steigenberger El Tahrir",
					Address = "Tahrir Square, Cairo",
					Rating = 4.5,
					CountryId = 1 // Linked to Egypt
				},
				new Hotel
				{
					Id = 2,
					Name = "Four Seasons San Stefano",
					Address = "Alexandria",
					Rating = 4.8,
					CountryId = 1 // Linked to Egypt
				},
				new Hotel
				{
					Id = 3,
					Name = "Atlantis The Palm",
					Address = "Palm Jumeirah, Dubai",
					Rating = 4.9,
					CountryId = 2 // Linked to UAE
				},
				new Hotel
				{
					Id = 4,
					Name = "Burj Al Arab",
					Address = "Jumeirah Beach, Dubai",
					Rating = 5.0,
					CountryId = 2 // Linked to UAE
				},
				new Hotel
				{
					Id = 5,
					Name = "Ritz-Carlton Jeddah",
					Address = "Al Hamra, Jeddah",
					Rating = 4.7,
					CountryId = 3 // Linked to KSA
				}
			);
		}
	}
}
