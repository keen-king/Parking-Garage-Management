using System.ComponentModel.DataAnnotations;

namespace ParkingGarageApi.Models;

public class CheckInRequest
{
    [Required]
    public string LicensePlate { get; set; } = string.Empty;

    [Required]
    public string CarType { get; set; } = string.Empty;
}
