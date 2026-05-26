# Parking Garage Management Web API — Design

## Overview

A RESTful Web API for managing a parking garage. .NET Web API with EF Core in-memory database. Manages parking spots, tracks cars entering/exiting, and calculates billing.

## Stack

- .NET 9 Web API
- Entity Framework Core (InMemory provider)
- Single flat hourly rate in `appsettings.json`

## Data Model

### Entities

```
Floor
  Id (int, PK)
  Name (string)               -- "Level 1", "Ground Floor"

Bay
  Id (int, PK)
  FloorId (int, FK → Floor)
  Name (string)               -- "Bay A", "Section North"

ParkingSpot
  Id (int, PK)
  FloorId (int, FK → Floor)
  BayId (int, FK → Bay)
  SpotNumber (string)         -- "A-01", human-readable
  Status (enum: Available | Occupied)
  Type (enum: Compact | Standard | Oversized | EV)

Car
  Id (int, PK)
  LicensePlate (string)
  AssignedSpotId (int?, FK → ParkingSpot)
  CarType (enum: Compact | Standard | Oversized | EV)
  CheckInTime (datetime)
  CheckOutTime (datetime?)
```

### Enums

**SpotType / CarType**: Compact, Standard, Oversized, EV

### Spot-Car Compatibility

| Spot Type    | Accepts Car Types              |
|-------------|--------------------------------|
| Compact     | Compact only                   |
| Standard    | Compact, Standard              |
| Oversized   | Compact, Standard, Oversized   |
| EV          | Compact, Standard, Oversized, EV |

### Seed Data

On startup, if no floors exist: create 2 floors, 3 bays per floor, 15 spots per floor (mix of types and statuses, roughly 60% available, 40% occupied). Spot numbers follow `{BayName}-{NN}` pattern.

## API Endpoints

### Floors
| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/floors` | List all floors |
| GET | `/api/floors/{id}` | Floor with its bays |
| GET | `/api/floors/{floorId}/bays` | Bays on a floor |

### Parking Spots
| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/spots` | All spots. `?available=true` for available only. `?type=compact` to filter by type. |
| GET | `/api/spots/{id}` | Single spot |
| PUT | `/api/spots/{id}/status` | Update status. Body: `{ "status": "Occupied" }` |

### Car Tracking
| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/cars/check-in` | Check in. Body: `{ "licensePlate": "ABC-123", "carType": "Standard" }`. Auto-assigns first compatible available spot (lowest Id first). |
| POST | `/api/cars/{id}/check-out` | Check out. Frees spot, records CheckOutTime. |

### Search & Billing
| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/cars/search?licensePlate=ABC-123` | Find car by plate |
| GET | `/api/cars/{id}/bill` | Bill: `{ "hours": 3, "rate": 5.00, "total": 15.00 }`. Hours rounded up to nearest hour. |

## Project Structure

```
ParkingGarageApi/
├── Controllers/
│   ├── FloorsController.cs
│   ├── SpotsController.cs
│   └── CarsController.cs
├── Services/
│   ├── ISpotService.cs / SpotService.cs
│   └── ICarService.cs / CarService.cs
├── Data/
│   ├── AppDbContext.cs
│   ├── SeedData.cs
│   └── Entities/
│       ├── Floor.cs
│       ├── Bay.cs
│       ├── ParkingSpot.cs
│       └── Car.cs
├── Models/
│   ├── Enums/
│   │   ├── SpotStatus.cs
│   │   ├── SpotType.cs
│   │   └── CarType.cs
│   ├── CheckInRequest.cs
│   ├── SpotStatusUpdateRequest.cs
│   ├── BillResponse.cs
│   └── SpotResponse.cs
├── appsettings.json
└── Program.cs
```

## Error Handling

Standard HTTP status codes:
- `200` — success
- `201` — car checked in
- `400` — bad request (invalid car/spot type, no compatible spots available, invalid status value)
- `404` — resource not found
- `409` — conflict (spot already occupied, car already checked in, license plate already parked)

## Rate Calculation

- Rate read from `appsettings.json` (`Billing:HourlyRate`, default `5.00`)
- Hours = `Ceiling((CheckOutTime - CheckInTime).TotalHours)`, minimum 1 hour
- `total = hours * rate`

If the car is not yet checked out, the bill is calculated from `CheckInTime` to the current time.

## What's Out of Scope

- Authentication / authorization (explicitly not required)
- Persistent database (InMemory provider, data resets on restart)
- Multi-tenancy / multiple garages (single garage assumed)
- Partial hours for billing (rounded up to next full hour)
