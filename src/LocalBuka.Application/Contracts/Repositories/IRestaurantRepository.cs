using LocalBuka.Application.Features.Restaurants;
using LocalBuka.Domain.Entities;

namespace LocalBuka.Application.Contracts.Repositories;

public interface IRestaurantRepository
{
    Task<(List<Restaurant> Items, int Total)> SearchAsync(RestaurantQuery query, CancellationToken ct);
    Task<Restaurant?> FindAsync(Guid id, CancellationToken ct);
}
