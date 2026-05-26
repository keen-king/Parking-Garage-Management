using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using ParkingGarageApi.Data;
using ParkingGarageApi.Data.Entities;
using ParkingGarageApi.Models.Enums;
using ParkingGarageApi.Services;

namespace ParkingGarageApi.Tests.Services;

public class CarServiceTests
{
    private AppDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AppDbContext(options);
    }

    private IConfiguration CreateConfig(decimal hourlyRate = 5.00m)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Billing:HourlyRate"] = hourlyRate.ToString()
            })
            .Build();
    }

    [Fact]
    public async Task CheckIn_Success_AssignsSpotAndMarksOccupied()
    {
        var db = CreateDbContext("CheckIn_Success");
        var spot = new ParkingSpot { Id = 5, SpotNumber = "B-02", Status = SpotStatus.Available, Type = SpotType.Standard };
        db.ParkingSpots.Add(spot);
        await db.SaveChangesAsync();

        var spotServiceMock = new Mock<ISpotService>();
        spotServiceMock.Setup(s => s.GetFirstAvailableSpotAsync(CarType.Standard))
            .ReturnsAsync(spot);

        var service = new CarService(db, spotServiceMock.Object, CreateConfig());

        var car = await service.CheckInAsync("ABC-123", "Standard");

        Assert.Equal("ABC-123", car.LicensePlate);
        Assert.Equal(CarType.Standard, car.CarType);
        Assert.Equal(5, car.AssignedSpotId);
        Assert.Equal(SpotStatus.Occupied, spot.Status);

        var savedCar = await db.Cars.FindAsync(car.Id);
        Assert.NotNull(savedCar);
    }

    [Fact]
    public async Task CheckIn_InvalidCarType_ThrowsArgumentException()
    {
        var db = CreateDbContext("CheckIn_InvalidType");
        var spotServiceMock = new Mock<ISpotService>();
        var service = new CarService(db, spotServiceMock.Object, CreateConfig());

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CheckInAsync("ABC-123", "Helicopter"));

        Assert.Contains("Helicopter", ex.Message);
    }

    [Fact]
    public async Task CheckIn_AlreadyParked_ThrowsInvalidOperationException()
    {
        var db = CreateDbContext("CheckIn_AlreadyParked");
        db.Cars.Add(new Car
        {
            Id = 1,
            LicensePlate = "ABC-123",
            CarType = CarType.Standard,
            AssignedSpotId = 1,
            CheckInTime = DateTime.UtcNow.AddHours(-1)
        });
        await db.SaveChangesAsync();

        var spotServiceMock = new Mock<ISpotService>();
        var service = new CarService(db, spotServiceMock.Object, CreateConfig());

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CheckInAsync("ABC-123", "Standard"));

        Assert.Contains("already parked", ex.Message);
    }

    [Fact]
    public async Task CheckIn_NoCompatibleSpot_ThrowsInvalidOperationException()
    {
        var db = CreateDbContext("CheckIn_NoSpot");
        var spotServiceMock = new Mock<ISpotService>();
        spotServiceMock.Setup(s => s.GetFirstAvailableSpotAsync(It.IsAny<CarType>()))
            .ReturnsAsync((ParkingSpot?)null);

        var service = new CarService(db, spotServiceMock.Object, CreateConfig());

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CheckInAsync("ABC-123", "Standard"));

        Assert.Contains("No available spot", ex.Message);
    }

    [Fact]
    public async Task CheckOut_Success_FreesSpotAndStampsTime()
    {
        var db = CreateDbContext("CheckOut_Success");
        var spot = new ParkingSpot { Id = 1, SpotNumber = "A-01", Status = SpotStatus.Occupied };
        db.ParkingSpots.Add(spot);
        var car = new Car
        {
            Id = 1,
            LicensePlate = "ABC-123",
            CarType = CarType.Standard,
            AssignedSpotId = 1,
            AssignedSpot = spot,
            CheckInTime = DateTime.UtcNow.AddHours(-2)
        };
        db.Cars.Add(car);
        await db.SaveChangesAsync();

        var spotServiceMock = new Mock<ISpotService>();
        var service = new CarService(db, spotServiceMock.Object, CreateConfig());

        var result = await service.CheckOutAsync(1);

        Assert.NotNull(result.CheckOutTime);
        Assert.Null(result.AssignedSpotId);
        Assert.Equal(SpotStatus.Available, spot.Status);
    }

    [Fact]
    public async Task CheckOut_NotFound_ThrowsKeyNotFound()
    {
        var db = CreateDbContext("CheckOut_NotFound");
        var spotServiceMock = new Mock<ISpotService>();
        var service = new CarService(db, spotServiceMock.Object, CreateConfig());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.CheckOutAsync(999));
    }

    [Fact]
    public async Task CheckOut_AlreadyCheckedOut_ThrowsInvalidOperation()
    {
        var db = CreateDbContext("CheckOut_Already");
        db.Cars.Add(new Car
        {
            Id = 1,
            LicensePlate = "ABC-123",
            CarType = CarType.Standard,
            CheckInTime = DateTime.UtcNow.AddHours(-2),
            CheckOutTime = DateTime.UtcNow.AddHours(-1)
        });
        await db.SaveChangesAsync();

        var spotServiceMock = new Mock<ISpotService>();
        var service = new CarService(db, spotServiceMock.Object, CreateConfig());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CheckOutAsync(1));
    }

    [Fact]
    public async Task SearchByPlate_Found_ReturnsCar()
    {
        var db = CreateDbContext("Search_Found");
        var car = new Car
        {
            Id = 1,
            LicensePlate = "XYZ-999",
            CarType = CarType.EV,
            AssignedSpotId = 3,
            CheckInTime = DateTime.UtcNow
        };
        db.Cars.Add(car);
        await db.SaveChangesAsync();

        var spotServiceMock = new Mock<ISpotService>();
        var service = new CarService(db, spotServiceMock.Object, CreateConfig());

        var result = await service.SearchByPlateAsync("XYZ-999");

        Assert.NotNull(result);
        Assert.Equal("XYZ-999", result!.LicensePlate);
        Assert.Equal(CarType.EV, result.CarType);
    }

    [Fact]
    public async Task SearchByPlate_NotFound_ReturnsNull()
    {
        var db = CreateDbContext("Search_NotFound");
        var spotServiceMock = new Mock<ISpotService>();
        var service = new CarService(db, spotServiceMock.Object, CreateConfig());

        var result = await service.SearchByPlateAsync("NONEXISTENT");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetBill_CheckedOut_CalculatesTotal()
    {
        var db = CreateDbContext("Bill_CheckedOut");
        db.Cars.Add(new Car
        {
            Id = 1,
            LicensePlate = "ABC-123",
            CarType = CarType.Standard,
            CheckInTime = new DateTime(2026, 5, 26, 8, 0, 0, DateTimeKind.Utc),
            CheckOutTime = new DateTime(2026, 5, 26, 11, 30, 0, DateTimeKind.Utc) // 3.5 hours → 4
        });
        await db.SaveChangesAsync();

        var spotServiceMock = new Mock<ISpotService>();
        var service = new CarService(db, spotServiceMock.Object, CreateConfig(10.00m));

        var result = await service.GetBillAsync(1);

        Assert.Equal(4, result.Hours); // 3.5 rounded up to 4
        Assert.Equal(10.00m, result.Rate);
        Assert.Equal(40.00m, result.Total);
    }

    [Fact]
    public async Task GetBill_StillParked_UsesCurrentTime()
    {
        var db = CreateDbContext("Bill_StillParked");
        db.Cars.Add(new Car
        {
            Id = 1,
            LicensePlate = "ABC-123",
            CarType = CarType.Standard,
            CheckInTime = DateTime.UtcNow.AddMinutes(-30), // 30 minutes ago
            CheckOutTime = null
        });
        await db.SaveChangesAsync();

        var spotServiceMock = new Mock<ISpotService>();
        var service = new CarService(db, spotServiceMock.Object, CreateConfig(5.00m));

        var result = await service.GetBillAsync(1);

        Assert.Null(result.CheckOutTime);
        Assert.Equal(1, result.Hours); // ceiling(0.5) = 1, max(1, 1) = 1
        Assert.Equal(5.00m, result.Total);
    }

    [Fact]
    public async Task GetBill_NotFound_ThrowsKeyNotFound()
    {
        var db = CreateDbContext("Bill_NotFound");
        var spotServiceMock = new Mock<ISpotService>();
        var service = new CarService(db, spotServiceMock.Object, CreateConfig());

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.GetBillAsync(999));
    }
}
