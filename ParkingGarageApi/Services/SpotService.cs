using Microsoft.EntityFrameworkCore;
using ParkingGarageApi.Data;
using ParkingGarageApi.Data.Entities;
using ParkingGarageApi.Models;
using ParkingGarageApi.Models.Enums;

namespace ParkingGarageApi.Services;

public class SpotService : ISpotService
{
    private readonly AppDbContext _db;

    private static readonly Dictionary<SpotType, HashSet<CarType>> CompatibilityMap = new()
    {
        [SpotType.Compact] = new() { CarType.Compact },
        [SpotType.Standard] = new() { CarType.Compact, CarType.Standard },
        [SpotType.Oversized] = new() { CarType.Compact, CarType.Standard, CarType.Oversized },
        [SpotType.EV] = new() { CarType.Compact, CarType.Standard, CarType.Oversized, CarType.EV },
    };

    public SpotService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<SpotResponse>> GetAllAsync(bool? available, SpotType? type)
    {
        var query = _db.ParkingSpots
            .Include(s => s.Floor)
            .Include(s => s.Bay)
            .AsQueryable();

        if (available == true)
            query = query.Where(s => s.Status == SpotStatus.Available);

        if (type.HasValue)
            query = query.Where(s => s.Type == type.Value);

        return await query
            .OrderBy(s => s.Id)
            .Select(s => MapToResponse(s))
            .ToListAsync();
    }

    public async Task<SpotResponse?> GetByIdAsync(int id)
    {
        var spot = await _db.ParkingSpots
            .Include(s => s.Floor)
            .Include(s => s.Bay)
            .FirstOrDefaultAsync(s => s.Id == id);

        return spot is null ? null : MapToResponse(spot);
    }

    public async Task UpdateStatusAsync(int id, SpotStatus status)
    {
        var spot = await _db.ParkingSpots.FindAsync(id);
        if (spot is null)
            throw new KeyNotFoundException($"Spot {id} not found.");

        spot.Status = status;
        await _db.SaveChangesAsync();
    }

    public async Task<ParkingSpot?> GetFirstAvailableSpotAsync(CarType carType)
    {
        var compatibleTypes = CompatibilityMap
            .Where(kv => kv.Value.Contains(carType))
            .Select(kv => kv.Key)
            .ToHashSet();

        return await _db.ParkingSpots
            .Where(s => s.Status == SpotStatus.Available && compatibleTypes.Contains(s.Type))
            .OrderBy(s => s.Id)
            .FirstOrDefaultAsync();
    }

    private static SpotResponse MapToResponse(ParkingSpot s) => new()
    {
        Id = s.Id,
        FloorName = s.Floor.Name,
        BayName = s.Bay.Name,
        SpotNumber = s.SpotNumber,
        Status = s.Status.ToString(),
        Type = s.Type.ToString()
    };
}
