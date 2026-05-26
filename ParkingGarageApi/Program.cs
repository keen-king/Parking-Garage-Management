using Microsoft.EntityFrameworkCore;
using ParkingGarageApi.Data;
using ParkingGarageApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ParkingGarageDb"));
builder.Services.AddScoped<ISpotService, SpotService>();
builder.Services.AddScoped<ICarService, CarService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    SeedData.Initialize(db);
}

app.MapControllers();
app.Run();
