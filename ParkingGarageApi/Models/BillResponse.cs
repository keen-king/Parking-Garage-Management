namespace ParkingGarageApi.Models;

public class BillResponse
{
    public int CarId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public int Hours { get; set; }
    public decimal Rate { get; set; }
    public decimal Total { get; set; }
}
