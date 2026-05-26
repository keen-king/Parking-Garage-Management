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
