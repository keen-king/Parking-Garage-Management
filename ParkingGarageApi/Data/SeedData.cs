using ParkingGarageApi.Data.Entities;
using ParkingGarageApi.Models.Enums;

namespace ParkingGarageApi.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        if (db.Floors.Any()) return;

        var spotTypes = new[] { SpotType.Compact, SpotType.Standard, SpotType.Oversized, SpotType.EV };
        var random = new Random(42);
        int spotId = 1;

        for (int floorNum = 1; floorNum <= 2; floorNum++)
        {
            var floor = new Floor { Name = $"Level {floorNum}" };
            db.Floors.Add(floor);

            foreach (var bayName in new[] { "A", "B", "C" })
            {
                var bay = new Bay { Name = $"Bay {bayName}", Floor = floor };
                db.Bays.Add(bay);

                for (int spotNum = 1; spotNum <= 5; spotNum++)
                {
                    var type = spotTypes[(spotNum - 1) % 4];
                    var status = random.NextDouble() < 0.6
                        ? SpotStatus.Available
                        : SpotStatus.Occupied;

                    db.ParkingSpots.Add(new ParkingSpot
                    {
                        Id = spotId++,
                        SpotNumber = $"{bayName}-{spotNum:D2}",
                        Type = type,
                        Status = status,
                        Floor = floor,
                        Bay = bay
                    });
                }
            }
        }

        db.SaveChanges();
    }
}
