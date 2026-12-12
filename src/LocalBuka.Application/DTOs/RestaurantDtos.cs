namespace LocalBuka.Application.DTOs;

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public bool HasMore => (long)Page * PageSize < TotalCount;
}

public record RestaurantDto(
    Guid Id,
    string Name,
    string ImageUrl,
    string Description,
    IReadOnlyList<string> Cuisines,
    IReadOnlyList<string> DietaryOptions,
    int PriceTier,
    double Rating,
    int DeliveryTimeMinutes,
    bool IsOpen);
