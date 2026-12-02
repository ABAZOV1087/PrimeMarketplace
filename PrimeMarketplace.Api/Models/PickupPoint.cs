namespace PrimeMarketplace.Api.Models;

public class PickupPoint
{
    public int Id { get; set; }
    public string Address { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = "09:00 - 21:00";
    public List<Order> Orders { get; set; } = [];
}
