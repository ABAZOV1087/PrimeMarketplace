namespace PrimeMarketplace.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public int PackQuantity { get; set; } = 1;
    public bool IsAvailable { get; set; } = true;
    public List<Review> Reviews { get; set; } = [];
}
