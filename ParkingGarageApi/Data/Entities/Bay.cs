using System.ComponentModel.DataAnnotations;

namespace ParkingGarageApi.Data.Entities;

public class Bay
{
    public int Id { get; set; }

    public int FloorId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public Floor Floor { get; set; } = null!;
    public List<ParkingSpot> Spots { get; set; } = new();
}
