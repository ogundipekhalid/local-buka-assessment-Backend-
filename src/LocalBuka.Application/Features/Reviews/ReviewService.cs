using LocalBuka.Application.Contracts.Repositories;
using LocalBuka.Application.DTOs;
using LocalBuka.Application.Exceptions;
using LocalBuka.Domain.Entities;

namespace LocalBuka.Application.Features.Reviews;

public class ReviewService(IReviewRepository reviews, IRestaurantRepository restaurants, IUserRepository users)
{
    public async Task<List<ReviewDto>> ListAsync(Guid restaurantId, int page, CancellationToken ct)
    {
        await EnsureRestaurant(restaurantId, ct);
        return await reviews.ListAsync(restaurantId, Math.Clamp(page, 1, 100000), ct);
    }

    public async Task<ReviewDto> AddAsync(Guid restaurantId, Guid userId, ReviewRequest request, CancellationToken ct)
    {
        var user = await users.FindByIdAsync(userId, ct)
            ?? throw new AuthFailedException("Account not found.");
        await EnsureRestaurant(restaurantId, ct);

        var review = new Review(userId, restaurantId, request.Rating ?? 0, request.Comment);
        await reviews.AddAsync(review, ct);
        return new(review.Id, user.FullName, review.Rating, review.Comment, review.CreatedAt);
    }

    private async Task EnsureRestaurant(Guid id, CancellationToken ct)
    {
        if (await restaurants.FindAsync(id, ct) is null)
            throw new NotFoundException("Restaurant not found.");
    }
}
