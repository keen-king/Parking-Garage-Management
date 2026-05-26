# Parking Garage Management Web API — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a .NET Web API for managing a parking garage — floors, bays, spots, car check-in/out, search, and billing — using EF Core InMemory.

**Architecture:** Traditional layered: Controllers → Services → EF Core DbContext. Services hold business logic (spot-car compatibility, rate calculation). Thin controllers handle HTTP concerns only. Seed data populates the in-memory database on startup.

**Tech Stack:** .NET 10 Web API, EF Core 10 InMemory, System.Text.Json

---

### Task 1: Scaffold the project and add packages

**Files:**
- Create: `ParkingGarageApi/` project directory

- [ ] **Step 1: Create the Web API project**

Run: `dotnet new webapi -n ParkingGarageApi -o "D:/workspace/Parking Garage Management/ParkingGarageApi" --no-https`
Expected: "The template 'ASP.NET Core Web API' was created successfully."

- [ ] **Step 2: Add EF Core InMemory package**

Run: `dotnet add "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj" package Microsoft.EntityFrameworkCore.InMemory`
Expected: Package installed successfully.

- [ ] **Step 3: Delete the default template WeatherForecast files**

Run:
```
rm "D:/workspace/Parking Garage Management/ParkingGarageApi/WeatherForecast.cs" 2>/dev/null; rm "D:/workspace/Parking Garage Management/ParkingGarageApi/Controllers/WeatherForecastController.cs" 2>/dev/null
```

- [ ] **Step 4: Verify the project builds**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 2: Create enums

**Files:**
- Create: `ParkingGarageApi/Models/Enums/SpotStatus.cs`
- Create: `ParkingGarageApi/Models/Enums/SpotType.cs`
- Create: `ParkingGarageApi/Models/Enums/CarType.cs`

- [ ] **Step 1: Create directories**

Run:
```
mkdir -p "D:/workspace/Parking Garage Management/ParkingGarageApi/Models/Enums"
mkdir -p "D:/workspace/Parking Garage Management/ParkingGarageApi/Data/Entities"
mkdir -p "D:/workspace/Parking Garage Management/ParkingGarageApi/Services"
```

- [ ] **Step 2: Create SpotStatus.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Models/Enums/SpotStatus.cs`:

```csharp
namespace ParkingGarageApi.Models.Enums;

public enum SpotStatus
{
    Available,
    Occupied
}
```

- [ ] **Step 3: Create SpotType.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Models/Enums/SpotType.cs`:

```csharp
namespace ParkingGarageApi.Models.Enums;

public enum SpotType
{
    Compact,
    Standard,
    Oversized,
    EV
}
```

- [ ] **Step 4: Create CarType.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Models/Enums/CarType.cs`:

```csharp
namespace ParkingGarageApi.Models.Enums;

public enum CarType
{
    Compact,
    Standard,
    Oversized,
    EV
}
```

- [ ] **Step 5: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 3: Create entities

**Files:**
- Create: `ParkingGarageApi/Data/Entities/Floor.cs`
- Create: `ParkingGarageApi/Data/Entities/Bay.cs`
- Create: `ParkingGarageApi/Data/Entities/ParkingSpot.cs`
- Create: `ParkingGarageApi/Data/Entities/Car.cs`

- [ ] **Step 1: Create Floor.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Data/Entities/Floor.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace ParkingGarageApi.Data.Entities;

public class Floor
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public List<Bay> Bays { get; set; } = new();
    public List<ParkingSpot> Spots { get; set; } = new();
}
```

- [ ] **Step 2: Create Bay.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Data/Entities/Bay.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace ParkingGarageApi.Data.Entities;

public class Bay
{
    public int Id { get; set; }

    public int FloorId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public Floor Floor { get; set; } = null!;
    public List<ParkingSpot> Spots { get; set; } = new();
}
```

- [ ] **Step 3: Create ParkingSpot.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Data/Entities/ParkingSpot.cs`:

```csharp
using System.ComponentModel.DataAnnotations;
using ParkingGarageApi.Models.Enums;

namespace ParkingGarageApi.Data.Entities;

public class ParkingSpot
{
    public int Id { get; set; }

    public int FloorId { get; set; }
    public int BayId { get; set; }

    [Required]
    [MaxLength(20)]
    public string SpotNumber { get; set; } = string.Empty;

    public SpotStatus Status { get; set; } = SpotStatus.Available;
    public SpotType Type { get; set; } = SpotType.Standard;

    public Floor Floor { get; set; } = null!;
    public Bay Bay { get; set; } = null!;
    public Car? Car { get; set; }
}
```

- [ ] **Step 4: Create Car.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Data/Entities/Car.cs`:

```csharp
using System.ComponentModel.DataAnnotations;
using ParkingGarageApi.Models.Enums;

namespace ParkingGarageApi.Data.Entities;

public class Car
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string LicensePlate { get; set; } = string.Empty;

    public int? AssignedSpotId { get; set; }
    public CarType CarType { get; set; } = CarType.Standard;
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }

    public ParkingSpot? AssignedSpot { get; set; }
}
```

- [ ] **Step 5: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 4: Create DbContext

**Files:**
- Create: `ParkingGarageApi/Data/AppDbContext.cs`

- [ ] **Step 1: Create AppDbContext.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Data/AppDbContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using ParkingGarageApi.Data.Entities;

namespace ParkingGarageApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Floor> Floors => Set<Floor>();
    public DbSet<Bay> Bays => Set<Bay>();
    public DbSet<ParkingSpot> ParkingSpots => Set<ParkingSpot>();
    public DbSet<Car> Cars => Set<Car>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bay>()
            .HasOne(b => b.Floor)
            .WithMany(f => f.Bays)
            .HasForeignKey(b => b.FloorId);

        modelBuilder.Entity<ParkingSpot>()
            .HasOne(s => s.Floor)
            .WithMany(f => f.Spots)
            .HasForeignKey(s => s.FloorId);

        modelBuilder.Entity<ParkingSpot>()
            .HasOne(s => s.Bay)
            .WithMany(b => b.Spots)
            .HasForeignKey(s => s.BayId);

        modelBuilder.Entity<Car>()
            .HasOne(c => c.AssignedSpot)
            .WithOne(s => s.Car)
            .HasForeignKey<Car>(c => c.AssignedSpotId);

        modelBuilder.Entity<Car>()
            .HasIndex(c => c.LicensePlate);
    }
}
```

- [ ] **Step 2: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 5: Create DTOs

**Files:**
- Create: `ParkingGarageApi/Models/CheckInRequest.cs`
- Create: `ParkingGarageApi/Models/SpotStatusUpdateRequest.cs`
- Create: `ParkingGarageApi/Models/BillResponse.cs`
- Create: `ParkingGarageApi/Models/SpotResponse.cs`

- [ ] **Step 1: Create SpotResponse.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Models/SpotResponse.cs`:

```csharp
namespace ParkingGarageApi.Models;

public class SpotResponse
{
    public int Id { get; set; }
    public string FloorName { get; set; } = string.Empty;
    public string BayName { get; set; } = string.Empty;
    public string SpotNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}
```

- [ ] **Step 2: Create CheckInRequest.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Models/CheckInRequest.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace ParkingGarageApi.Models;

public class CheckInRequest
{
    [Required]
    public string LicensePlate { get; set; } = string.Empty;

    [Required]
    public string CarType { get; set; } = string.Empty;
}
```

- [ ] **Step 3: Create SpotStatusUpdateRequest.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Models/SpotStatusUpdateRequest.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace ParkingGarageApi.Models;

public class SpotStatusUpdateRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
```

- [ ] **Step 4: Create BillResponse.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Models/BillResponse.cs`:

```csharp
namespace ParkingGarageApi.Models;

public class BillResponse
{
    public int CarId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public int Hours { get; set; }
    public decimal Rate { get; set; }
    public decimal Total { get; set; }
}
```

- [ ] **Step 5: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 6: Create seed data

**Files:**
- Create: `ParkingGarageApi/Data/SeedData.cs`

- [ ] **Step 1: Create SeedData.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Data/SeedData.cs`:

```csharp
using ParkingGarageApi.Data.Entities;
using ParkingGarageApi.Models.Enums;

namespace ParkingGarageApi.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        if (db.Floors.Any()) return;

        var spotTypes = new[] { SpotType.Compact, SpotType.Standard, SpotType.Oversized, SpotType.EV };
        var random = new Random(42); // fixed seed for reproducibility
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
```

- [ ] **Step 2: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 7: Configure appsettings.json

**Files:**
- Modify: `ParkingGarageApi/appsettings.json`

- [ ] **Step 1: Update appsettings.json**

Read the file first, then replace it with:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Billing": {
    "HourlyRate": 5.00
  }
}
```

---

### Task 8: Create SpotService

**Files:**
- Create: `ParkingGarageApi/Services/ISpotService.cs`
- Create: `ParkingGarageApi/Services/SpotService.cs`

- [ ] **Step 1: Create ISpotService.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Services/ISpotService.cs`:

```csharp
using ParkingGarageApi.Data.Entities;
using ParkingGarageApi.Models;
using ParkingGarageApi.Models.Enums;

namespace ParkingGarageApi.Services;

public interface ISpotService
{
    Task<List<SpotResponse>> GetAllAsync(bool? available, SpotType? type);
    Task<SpotResponse?> GetByIdAsync(int id);
    Task UpdateStatusAsync(int id, SpotStatus status);
    Task<ParkingSpot?> GetFirstAvailableSpotAsync(CarType carType);
}
```

- [ ] **Step 2: Create SpotService.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Services/SpotService.cs`:

```csharp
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
```

- [ ] **Step 3: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 9: Create CarService

**Files:**
- Create: `ParkingGarageApi/Services/ICarService.cs`
- Create: `ParkingGarageApi/Services/CarService.cs`

- [ ] **Step 1: Create ICarService.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Services/ICarService.cs`:

```csharp
using ParkingGarageApi.Data.Entities;
using ParkingGarageApi.Models;

namespace ParkingGarageApi.Services;

public interface ICarService
{
    Task<Car> CheckInAsync(string licensePlate, string carType);
    Task<Car> CheckOutAsync(int carId);
    Task<Car?> SearchByPlateAsync(string licensePlate);
    Task<BillResponse> GetBillAsync(int carId);
}
```

- [ ] **Step 2: Create CarService.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Services/CarService.cs`:

```csharp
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
```

- [ ] **Step 3: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 10: Wire up Program.cs

**Files:**
- Modify: `ParkingGarageApi/Program.cs`

- [ ] **Step 1: Read current Program.cs, then replace it**

Read the existing file at `D:/workspace/Parking Garage Management/ParkingGarageApi/Program.cs`, then write:

```csharp
using Microsoft.EntityFrameworkCore;
using ParkingGarageApi.Data;
using ParkingGarageApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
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
```

- [ ] **Step 2: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 11: Create FloorsController

**Files:**
- Create: `ParkingGarageApi/Controllers/FloorsController.cs`

- [ ] **Step 1: Create FloorsController.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Controllers/FloorsController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkingGarageApi.Data;

namespace ParkingGarageApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FloorsController : ControllerBase
{
    private readonly AppDbContext _db;

    public FloorsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var floors = await _db.Floors
            .Select(f => new { f.Id, f.Name })
            .ToListAsync();

        return Ok(floors);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var floor = await _db.Floors
            .Include(f => f.Bays)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (floor is null)
            return NotFound();

        return Ok(new
        {
            floor.Id,
            floor.Name,
            Bays = floor.Bays.Select(b => new { b.Id, b.Name })
        });
    }

    [HttpGet("{floorId}/bays")]
    public async Task<IActionResult> GetBays(int floorId)
    {
        var floorExists = await _db.Floors.AnyAsync(f => f.Id == floorId);
        if (!floorExists)
            return NotFound();

        var bays = await _db.Bays
            .Where(b => b.FloorId == floorId)
            .Select(b => new { b.Id, b.Name })
            .ToListAsync();

        return Ok(bays);
    }
}
```

- [ ] **Step 2: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 12: Create SpotsController

**Files:**
- Create: `ParkingGarageApi/Controllers/SpotsController.cs`

- [ ] **Step 1: Create SpotsController.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Controllers/SpotsController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using ParkingGarageApi.Models;
using ParkingGarageApi.Models.Enums;
using ParkingGarageApi.Services;

namespace ParkingGarageApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpotsController : ControllerBase
{
    private readonly ISpotService _spotService;

    public SpotsController(ISpotService spotService)
    {
        _spotService = spotService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool? available = null,
        [FromQuery] string? type = null)
    {
        SpotType? spotType = null;
        if (!string.IsNullOrWhiteSpace(type))
        {
            if (!Enum.TryParse<SpotType>(type, ignoreCase: true, out var parsed))
                return BadRequest($"Invalid spot type: '{type}'. Valid values: Compact, Standard, Oversized, EV.");
            spotType = parsed;
        }

        var spots = await _spotService.GetAllAsync(available, spotType);
        return Ok(spots);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var spot = await _spotService.GetByIdAsync(id);
        if (spot is null)
            return NotFound();

        return Ok(spot);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] SpotStatusUpdateRequest request)
    {
        if (!Enum.TryParse<SpotStatus>(request.Status, ignoreCase: true, out var status))
            return BadRequest($"Invalid status: '{request.Status}'. Valid values: Available, Occupied.");

        try
        {
            await _spotService.UpdateStatusAsync(id, status);
            return Ok(new { message = $"Spot {id} status updated to {status}." });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
```

- [ ] **Step 2: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 13: Create CarsController

**Files:**
- Create: `ParkingGarageApi/Controllers/CarsController.cs`

- [ ] **Step 1: Create CarsController.cs**

Write `D:/workspace/Parking Garage Management/ParkingGarageApi/Controllers/CarsController.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using ParkingGarageApi.Models;
using ParkingGarageApi.Services;

namespace ParkingGarageApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly ICarService _carService;

    public CarsController(ICarService carService)
    {
        _carService = carService;
    }

    [HttpPost("check-in")]
    public async Task<IActionResult> CheckIn([FromBody] CheckInRequest request)
    {
        try
        {
            var car = await _carService.CheckInAsync(request.LicensePlate, request.CarType);
            return CreatedAtAction(nameof(CheckIn), new
            {
                car.Id,
                car.LicensePlate,
                car.CarType,
                car.AssignedSpotId,
                car.CheckInTime
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/check-out")]
    public async Task<IActionResult> CheckOut(int id)
    {
        try
        {
            var car = await _carService.CheckOutAsync(id);
            return Ok(new
            {
                car.Id,
                car.LicensePlate,
                car.CheckInTime,
                car.CheckOutTime
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
            return BadRequest(new { error = "License plate is required." });

        var car = await _carService.SearchByPlateAsync(licensePlate);
        if (car is null)
            return NotFound();

        return Ok(new
        {
            car.Id,
            car.LicensePlate,
            car.CarType,
            car.AssignedSpotId,
            car.CheckInTime,
            car.CheckOutTime
        });
    }

    [HttpGet("{id}/bill")]
    public async Task<IActionResult> GetBill(int id)
    {
        try
        {
            var bill = await _carService.GetBillAsync(id);
            return Ok(bill);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
```

- [ ] **Step 2: Verify build**

Run: `dotnet build "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`
Expected: Build succeeded.

---

### Task 14: Run and verify

- [ ] **Step 1: Start the API**

Run in background: `dotnet run --project "D:/workspace/Parking Garage Management/ParkingGarageApi/ParkingGarageApi.csproj"`

- [ ] **Step 2: Test GET /api/floors**

Run: `curl -s http://localhost:5000/api/floors | head -200`
Expected: JSON array of 2 floors.

- [ ] **Step 3: Test GET /api/floors/1**

Run: `curl -s http://localhost:5000/api/floors/1`
Expected: Floor with bays array.

- [ ] **Step 4: Test GET /api/floors/1/bays**

Run: `curl -s http://localhost:5000/api/floors/1/bays`
Expected: Array of 3 bays.

- [ ] **Step 5: Test GET /api/spots**

Run: `curl -s http://localhost:5000/api/spots | head -500`
Expected: Array of 30 spots.

- [ ] **Step 6: Test GET /api/spots?available=true**

Run: `curl -s "http://localhost:5000/api/spots?available=true" | head -200`
Expected: Only available spots.

- [ ] **Step 7: Test GET /api/spots?type=ev**

Run: `curl -s "http://localhost:5000/api/spots?type=ev" | head -200`
Expected: Only EV spots.

- [ ] **Step 8: Test PUT /api/spots/1/status**

Run:
```
curl -s -X PUT http://localhost:5000/api/spots/1/status -H "Content-Type: application/json" -d '{"status": "Occupied"}'
```
Expected: Success message.

- [ ] **Step 9: Test POST /api/cars/check-in**

Run:
```
curl -s -X POST http://localhost:5000/api/cars/check-in -H "Content-Type: application/json" -d '{"licensePlate": "ABC-123", "carType": "Standard"}'
```
Expected: 201 with car details.

- [ ] **Step 10: Test POST /api/cars/1/check-out**

Run: `curl -s -X POST http://localhost:5000/api/cars/1/check-out`
Expected: 200 with checkout details.

- [ ] **Step 11: Test GET /api/cars/search**

Run: `curl -s "http://localhost:5000/api/cars/search?licensePlate=ABC-123"`
Expected: Car details.

- [ ] **Step 12: Test GET /api/cars/1/bill**

Run: `curl -s http://localhost:5000/api/cars/1/bill`
Expected: Bill with hours, rate, total.

- [ ] **Step 13: Test error: check-in with incompatible type**

Run:
```
curl -s -X POST http://localhost:5000/api/cars/check-in -H "Content-Type: application/json" -d '{"licensePlate": "BIG-001", "carType": "Oversized"}'
```
Expected: If no available Oversized-compatible spots remain, 409 error.

- [ ] **Step 14: Test error: duplicate check-in**

Run:
```
curl -s -X POST http://localhost:5000/api/cars/check-in -H "Content-Type: application/json" -d '{"licensePlate": "ABC-123", "carType": "Standard"}'
```
Expected: 409 "already parked" error (if ABC-123 was re-checked in).

- [ ] **Step 15: Test error: invalid car type**

Run:
```
curl -s -X POST http://localhost:5000/api/cars/check-in -H "Content-Type: application/json" -d '{"licensePlate": "XYZ-999", "carType": "Helicopter"}'
```
Expected: 400 bad request.
