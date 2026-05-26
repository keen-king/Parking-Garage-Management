using System.ComponentModel.DataAnnotations;

namespace ParkingGarageApi.Models;

public class SpotStatusUpdateRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
