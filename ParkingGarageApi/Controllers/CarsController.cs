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
                CarType = car.CarType.ToString(),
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
            CarType = car.CarType.ToString(),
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
