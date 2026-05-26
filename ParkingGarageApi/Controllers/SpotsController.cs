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
