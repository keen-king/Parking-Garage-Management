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
