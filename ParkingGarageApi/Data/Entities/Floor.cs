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
