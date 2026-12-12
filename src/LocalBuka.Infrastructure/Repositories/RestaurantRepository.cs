using LocalBuka.Application.Contracts.Repositories;
using LocalBuka.Application.Features.Restaurants;
using LocalBuka.Domain.Entities;
using LocalBuka.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LocalBuka.Infrastructure.Repositories;

public class RestaurantRepository(AppDbContext db) : IRestaurantRepository
{
    public async Task<(List<Restaurant> Items, int Total)> SearchAsync(
        RestaurantQuery filters,
        CancellationToken ct)
    {
        var query = db.Restaurants.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var term = filters.Search.Trim().ToLower();
            query = query.Where(restaurant =>
                restaurant.Name.ToLower().Contains(term)
                || restaurant.Description.ToLower().Contains(term)
                || restaurant.Cuisines.Any(cuisine => cuisine.ToLower().Contains(term)));
        }

        if (filters.Cuisine.Length > 0)
            query = query.Where(restaurant => restaurant.Cuisines.Any(cuisine => filters.Cuisine.Contains(cuisine)));
        if (filters.PriceTier is { } tier)
            query = query.Where(restaurant => restaurant.PriceTier == tier);
        if (filters.MinRating is { } minimumRating)
            query = query.Where(restaurant => restaurant.Rating >= minimumRating);
        if (!string.IsNullOrWhiteSpace(filters.Dietary))
            query = query.Where(restaurant => restaurant.DietaryOptions.Contains(filters.Dietary));
        if (filters.OpenNow)
            query = query.Where(restaurant => restaurant.IsOpen);

        var total = await query.CountAsync(ct);
        var ordered = filters.Sort switch
        {
            RestaurantSort.DeliveryTime => query.OrderBy(restaurant => restaurant.DeliveryTimeMinutes),
            RestaurantSort.Price => query.OrderBy(restaurant => restaurant.PriceTier),
            _ => query.OrderByDescending(restaurant => restaurant.Rating)
        };

        var items = await ordered
            .ThenBy(restaurant => restaurant.Id)
            .Skip((filters.Page - 1) * filters.PageSize)
            .Take(filters.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<Restaurant?> FindAsync(Guid id, CancellationToken ct) =>
        db.Restaurants.AsNoTracking().FirstOrDefaultAsync(restaurant => restaurant.Id == id, ct);
}
