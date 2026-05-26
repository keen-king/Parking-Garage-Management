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
