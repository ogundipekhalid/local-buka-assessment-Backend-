using LocalBuka.Application.Contracts.Repositories;
using LocalBuka.Application.DTOs;
using LocalBuka.Domain.Entities;

namespace LocalBuka.Application.Features.Restaurants;

public class RestaurantService(IRestaurantRepository repository)
{
    public async Task<PagedResult<RestaurantDto>> SearchAsync(RestaurantQuery query, CancellationToken ct)
    {
        var (items, total) = await repository.SearchAsync(query, ct);
        return new(items.Select(Map).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<RestaurantDto?> GetAsync(Guid id, CancellationToken ct) =>
        await repository.FindAsync(id, ct) is { } restaurant ? Map(restaurant) : null;

    private static RestaurantDto Map(Restaurant restaurant) => new(
        restaurant.Id,
        restaurant.Name,
        restaurant.ImageUrl,
        restaurant.Description,
        restaurant.Cuisines,
        restaurant.DietaryOptions,
        restaurant.PriceTier,
        restaurant.Rating,
        restaurant.DeliveryTimeMinutes,
        restaurant.IsOpen);
}
