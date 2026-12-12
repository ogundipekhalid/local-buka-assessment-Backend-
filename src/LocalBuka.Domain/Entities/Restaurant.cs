namespace LocalBuka.Domain.Entities;

public class Restaurant : BaseEntity
{
    public required string Name { get; set; }
    public required string ImageUrl { get; set; }
    public required string Description { get; set; }
    public List<string> Cuisines { get; set; } = [];
    public List<string> DietaryOptions { get; set; } = [];
    public int PriceTier { get; set; }
    public double Rating { get; set; }
    public int DeliveryTimeMinutes { get; set; }
    public bool IsOpen { get; set; }
}
