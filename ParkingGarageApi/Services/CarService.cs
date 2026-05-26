using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ParkingGarageApi.Data;
using ParkingGarageApi.Data.Entities;
using ParkingGarageApi.Models;
using ParkingGarageApi.Models.Enums;

namespace ParkingGarageApi.Services;

public class CarService : ICarService
{
    private readonly AppDbContext _db;
    private readonly ISpotService _spotService;
    private readonly decimal _hourlyRate;

    public CarService(AppDbContext db, ISpotService spotService, IConfiguration config)
    {
        _db = db;
        _spotService = spotService;
        _hourlyRate = config.GetValue<decimal>("Billing:HourlyRate", 5.00m);
    }

    public async Task<Car> CheckInAsync(string licensePlate, string carType)
    {
        if (!Enum.TryParse<CarType>(carType, ignoreCase: true, out var parsedCarType))
            throw new ArgumentException($"Invalid car type: '{carType}'. Valid values: Compact, Standard, Oversized, EV.");

        var existing = await _db.Cars
            .FirstOrDefaultAsync(c => c.LicensePlate == licensePlate && c.CheckOutTime == null);

        if (existing is not null)
            throw new InvalidOperationException($"License plate '{licensePlate}' is already parked.");

        var spot = await _spotService.GetFirstAvailableSpotAsync(parsedCarType);
        if (spot is null)
            throw new InvalidOperationException($"No available spot compatible with car type '{carType}'.");

        spot.Status = SpotStatus.Occupied;

        var car = new Car
        {
            LicensePlate = licensePlate,
            CarType = parsedCarType,
            AssignedSpotId = spot.Id,
            CheckInTime = DateTime.UtcNow
        };

        _db.Cars.Add(car);
        await _db.SaveChangesAsync();

        return car;
    }

    public async Task<Car> CheckOutAsync(int carId)
    {
        var car = await _db.Cars
            .Include(c => c.AssignedSpot)
            .FirstOrDefaultAsync(c => c.Id == carId);

        if (car is null)
            throw new KeyNotFoundException($"Car {carId} not found.");

        if (car.CheckOutTime is not null)
            throw new InvalidOperationException("Car is already checked out.");

        car.CheckOutTime = DateTime.UtcNow;

        if (car.AssignedSpot is not null)
            car.AssignedSpot.Status = SpotStatus.Available;

        car.AssignedSpotId = null;
        await _db.SaveChangesAsync();

        return car;
    }

    public async Task<Car?> SearchByPlateAsync(string licensePlate)
    {
        return await _db.Cars
            .Include(c => c.AssignedSpot)
            .FirstOrDefaultAsync(c => c.LicensePlate == licensePlate);
    }

    public async Task<BillResponse> GetBillAsync(int carId)
    {
        var car = await _db.Cars.FindAsync(carId);
        if (car is null)
            throw new KeyNotFoundException($"Car {carId} not found.");

        var endTime = car.CheckOutTime ?? DateTime.UtcNow;
        var duration = endTime - car.CheckInTime;
        var hours = (int)Math.Ceiling(duration.TotalHours);
        hours = Math.Max(1, hours);

        return new BillResponse
        {
            CarId = car.Id,
            LicensePlate = car.LicensePlate,
            CheckInTime = car.CheckInTime,
            CheckOutTime = car.CheckOutTime,
            Hours = hours,
            Rate = _hourlyRate,
            Total = hours * _hourlyRate
        };
    }
}
