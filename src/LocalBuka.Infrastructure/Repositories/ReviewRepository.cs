using LocalBuka.Application.Contracts.Repositories;
using LocalBuka.Application.DTOs;
using LocalBuka.Domain.Entities;
using LocalBuka.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LocalBuka.Infrastructure.Repositories;

public class ReviewRepository(AppDbContext db) : IReviewRepository
{
    public Task<List<ReviewDto>> ListAsync(Guid restaurantId, int page, CancellationToken ct) =>
        db.Reviews
            .Where(review => review.RestaurantId == restaurantId)
            .OrderByDescending(review => review.CreatedAt)
            .ThenByDescending(review => review.Id)
            .Skip((page - 1) * 20)
            .Take(20)
            .Select(review => new ReviewDto(
                review.Id,
                review.User!.FullName,
                review.Rating,
                review.Comment,
                review.CreatedAt))
            .ToListAsync(ct);

    public async Task AddAsync(Review review, CancellationToken ct)
    {
        db.Reviews.Add(review);
        await db.SaveChangesAsync(ct);
    }
}
