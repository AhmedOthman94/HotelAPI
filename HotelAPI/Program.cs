using System.Xml.XPath;
using HotelAPI.Data;
using HotelAPI.Extensions;
using HotelAPI.Services;
using HotelAPI.Services.IServices;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAutoMapper(config => { },
	AppDomain.CurrentDomain.GetAssemblies()
);

builder.Services.AddDbContext<HotelDBContext>(opts => 
{
	opts.UseSqlServer(builder.Configuration["ConnectionStrings:HotelDB"]);
});

builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<IHotelService, HotelService>();

var app = builder.Build();

await app.MigrateDatabaseAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
