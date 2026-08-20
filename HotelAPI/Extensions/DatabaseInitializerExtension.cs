using System.Runtime.InteropServices;
using HotelAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelAPI.Extensions
{
	public static class DatabaseInitializerExtension
	{
		public static async Task<IHost> MigrateDatabaseAsync(this IHost app)
		{
			using var scope = app.Services.CreateScope();
			var context = scope.ServiceProvider.GetRequiredService<HotelDBContext>();

			await context.Database.MigrateAsync();

			return app;
		}
	}
}
