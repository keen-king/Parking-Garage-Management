# Add Unit Tests — Design

## Overview

Add xUnit unit tests with Moq for `SpotService` and `CarService` in the Parking Garage Management API.

## Approach

True unit tests — mock `AppDbContext` via `Mock<DbSet<T>>` backed by in-memory lists, mock `ISpotService` for `CarService` isolation, mock `IConfiguration` for rate configuration.

## Test Cases

### SpotServiceTests (9)
1. GetAllAsync returns all spots (no filter)
2. GetAllAsync with available=true returns only available
3. GetAllAsync with type filter returns only matching type
4. GetAllAsync with both filters returns intersection
5. GetByIdAsync found returns SpotResponse
6. GetByIdAsync not found returns null
7. UpdateStatusAsync valid id updates status
8. UpdateStatusAsync invalid id throws KeyNotFoundException
9. GetFirstAvailableSpot compatible car type returns spot
10. GetFirstAvailableSpot incompatible car type returns null

### CarServiceTests (12)
1. CheckIn success assigns spot, marks occupied
2. CheckIn invalid car type throws ArgumentException
3. CheckIn plate already parked throws InvalidOperationException
4. CheckIn no compatible spot throws InvalidOperationException
5. CheckOut success frees spot, stamps time
6. CheckOut not found throws KeyNotFoundException
7. CheckOut already checked out throws InvalidOperationException
8. SearchByPlate found returns car
9. SearchByPlate not found returns null
10. GetBill checked out calculates total (hours × rate)
11. GetBill still parked uses current time
12. GetBill not found throws KeyNotFoundException

## Project Structure

```
ParkingGarageApi.Tests/
├── ParkingGarageApi.Tests.csproj
├── Services/
│   ├── SpotServiceTests.cs
│   └── CarServiceTests.cs
```

## Packages
- xUnit
- Moq
- Microsoft.NET.Test.Sdk
- Microsoft.EntityFrameworkCore (for DbSet mocking)
