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
