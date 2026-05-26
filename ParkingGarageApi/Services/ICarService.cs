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
