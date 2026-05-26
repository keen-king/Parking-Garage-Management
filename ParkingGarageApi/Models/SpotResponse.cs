namespace ParkingGarageApi.Models;

public class SpotResponse
{
    public int Id { get; set; }
    public string FloorName { get; set; } = string.Empty;
    public string BayName { get; set; } = string.Empty;
    public string SpotNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}
