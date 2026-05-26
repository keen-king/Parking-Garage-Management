using Microsoft.EntityFrameworkCore;
using ParkingGarageApi.Data;
using ParkingGarageApi.Data.Entities;
using ParkingGarageApi.Models.Enums;
using ParkingGarageApi.Services;

namespace ParkingGarageApi.Tests.Services;

public class SpotServiceTests
{
    private AppDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AppDbContext(options);
    }

    private SpotService CreateService(AppDbContext db) => new(db);

    [Fact]
    public async Task GetAllAsync_NoFilter_ReturnsAllSpots()
    {
        var db = CreateDbContext("GetAll_NoFilter");
        db.Floors.Add(new Floor { Id = 1, Name = "Floor 1" });
        db.Bays.Add(new Bay { Id = 1, FloorId = 1, Name = "Bay A" });
        db.ParkingSpots.AddRange(
            new ParkingSpot { Id = 1, FloorId = 1, BayId = 1, SpotNumber = "A-01", Status = SpotStatus.Available, Type = SpotType.Standard },
            new ParkingSpot { Id = 2, FloorId = 1, BayId = 1, SpotNumber = "A-02", Status = SpotStatus.Occupied, Type = SpotType.Compact }
        );
        await db.SaveChangesAsync();

        var service = CreateService(db);
        var result = await service.GetAllAsync(null, null);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_AvailableTrue_ReturnsOnlyAvailable()
    {
        var db = CreateDbContext("GetAll_Available");
        db.Floors.Add(new Floor { Id = 1, Name = "Floor 1" });
        db.Bays.Add(new Bay { Id = 1, FloorId = 1, Name = "Bay A" });
        db.ParkingSpots.AddRange(
            new ParkingSpot { Id = 1, FloorId = 1, BayId = 1, SpotNumber = "A-01", Status = SpotStatus.Available, Type = SpotType.Standard },
            new ParkingSpot { Id = 2, FloorId = 1, BayId = 1, SpotNumber = "A-02", Status = SpotStatus.Occupied, Type = SpotType.Compact }
        );
        await db.SaveChangesAsync();

        var service = CreateService(db);
        var result = await service.GetAllAsync(true, null);

        Assert.Single(result);
        Assert.Equal(SpotStatus.Available.ToString(), result[0].Status);
    }

    [Fact]
    public async Task GetAllAsync_TypeFilter_ReturnsOnlyMatchingType()
    {
        var db = CreateDbContext("GetAll_TypeFilter");
        db.Floors.Add(new Floor { Id = 1, Name = "Floor 1" });
        db.Bays.Add(new Bay { Id = 1, FloorId = 1, Name = "Bay A" });
        db.ParkingSpots.AddRange(
            new ParkingSpot { Id = 1, FloorId = 1, BayId = 1, SpotNumber = "A-01", Status = SpotStatus.Available, Type = SpotType.EV },
            new ParkingSpot { Id = 2, FloorId = 1, BayId = 1, SpotNumber = "A-02", Status = SpotStatus.Available, Type = SpotType.Standard }
        );
        await db.SaveChangesAsync();

        var service = CreateService(db);
        var result = await service.GetAllAsync(null, SpotType.EV);

        Assert.Single(result);
        Assert.Equal(SpotType.EV.ToString(), result[0].Type);
    }

    [Fact]
    public async Task GetAllAsync_AvailableAndType_IntersectsFilters()
    {
        var db = CreateDbContext("GetAll_Intersect");
        db.Floors.Add(new Floor { Id = 1, Name = "Floor 1" });
        db.Bays.Add(new Bay { Id = 1, FloorId = 1, Name = "Bay A" });
        db.ParkingSpots.AddRange(
            new ParkingSpot { Id = 1, FloorId = 1, BayId = 1, SpotNumber = "A-01", Status = SpotStatus.Available, Type = SpotType.EV },
            new ParkingSpot { Id = 2, FloorId = 1, BayId = 1, SpotNumber = "A-02", Status = SpotStatus.Occupied, Type = SpotType.EV }
        );
        await db.SaveChangesAsync();

        var service = CreateService(db);
        var result = await service.GetAllAsync(true, SpotType.EV);

        Assert.Single(result);
        Assert.Equal(SpotStatus.Available.ToString(), result[0].Status);
    }

    [Fact]
    public async Task GetByIdAsync_Found_ReturnsSpotResponse()
    {
        var db = CreateDbContext("GetById_Found");
        db.Floors.Add(new Floor { Id = 1, Name = "Floor 1" });
        db.Bays.Add(new Bay { Id = 1, FloorId = 1, Name = "Bay A" });
        db.ParkingSpots.Add(new ParkingSpot { Id = 1, FloorId = 1, BayId = 1, SpotNumber = "A-01", Status = SpotStatus.Available, Type = SpotType.Standard });
        await db.SaveChangesAsync();

        var service = CreateService(db);
        var result = await service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Floor 1", result!.FloorName);
        Assert.Equal("Bay A", result.BayName);
        Assert.Equal("A-01", result.SpotNumber);
        Assert.Equal("Available", result.Status);
    }

    [Fact]
    public async Task GetByIdAsync_NotFound_ReturnsNull()
    {
        var db = CreateDbContext("GetById_NotFound");
        var service = CreateService(db);
        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateStatusAsync_ValidId_UpdatesStatus()
    {
        var db = CreateDbContext("UpdateStatus_Valid");
        db.Floors.Add(new Floor { Id = 1, Name = "Floor 1" });
        db.Bays.Add(new Bay { Id = 1, FloorId = 1, Name = "Bay A" });
        db.ParkingSpots.Add(new ParkingSpot { Id = 1, FloorId = 1, BayId = 1, SpotNumber = "A-01", Status = SpotStatus.Available, Type = SpotType.Standard });
        await db.SaveChangesAsync();

        var service = CreateService(db);
        await service.UpdateStatusAsync(1, SpotStatus.Occupied);

        var spot = await db.ParkingSpots.FindAsync(1);
        Assert.Equal(SpotStatus.Occupied, spot!.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_InvalidId_ThrowsKeyNotFound()
    {
        var db = CreateDbContext("UpdateStatus_Invalid");
        var service = CreateService(db);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.UpdateStatusAsync(999, SpotStatus.Occupied));
    }

    [Fact]
    public async Task GetFirstAvailableSpot_CompatibleCarType_ReturnsSpot()
    {
        var db = CreateDbContext("FirstAvailable_Compatible");
        db.Floors.Add(new Floor { Id = 1, Name = "Floor 1" });
        db.Bays.Add(new Bay { Id = 1, FloorId = 1, Name = "Bay A" });
        db.ParkingSpots.AddRange(
            new ParkingSpot { Id = 1, FloorId = 1, BayId = 1, SpotNumber = "A-01", Status = SpotStatus.Available, Type = SpotType.Compact },
            new ParkingSpot { Id = 2, FloorId = 1, BayId = 1, SpotNumber = "A-02", Status = SpotStatus.Available, Type = SpotType.Standard }
        );
        await db.SaveChangesAsync();

        var service = CreateService(db);
        var result = await service.GetFirstAvailableSpotAsync(CarType.Standard);

        Assert.NotNull(result);
        Assert.Equal(2, result!.Id); // lowest id compatible: Standard spot (Compact only accepts Compact)
    }

    [Fact]
    public async Task GetFirstAvailableSpot_IncompatibleCarType_ReturnsNull()
    {
        var db = CreateDbContext("FirstAvailable_Incompatible");
        db.Floors.Add(new Floor { Id = 1, Name = "Floor 1" });
        db.Bays.Add(new Bay { Id = 1, FloorId = 1, Name = "Bay A" });
        db.ParkingSpots.Add(new ParkingSpot { Id = 1, FloorId = 1, BayId = 1, SpotNumber = "A-01", Status = SpotStatus.Available, Type = SpotType.Compact });
        await db.SaveChangesAsync();

        var service = CreateService(db);
        var result = await service.GetFirstAvailableSpotAsync(CarType.Oversized);

        Assert.Null(result);
    }
}
