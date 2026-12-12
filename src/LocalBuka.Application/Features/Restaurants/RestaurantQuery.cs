using System.ComponentModel.DataAnnotations;

namespace LocalBuka.Application.Features.Restaurants;

public enum RestaurantSort
{
    Rating,
    DeliveryTime,
    Price
}

public class RestaurantQuery
{
    [StringLength(100)] public string? Search { get; set; }
    public string[] Cuisine { get; set; } = [];
    [Range(1, 4)] public int? PriceTier { get; set; }
    [Range(0, 5)] public double? MinRating { get; set; }
    public string? Dietary { get; set; }
    public bool OpenNow { get; set; }
    [EnumDataType(typeof(RestaurantSort))] public RestaurantSort Sort { get; set; }
    [Range(1, 100000)] public int Page { get; set; } = 1;
    [Range(1, 50)] public int PageSize { get; set; } = 10;
}
