using LocalBuka.Application.DTOs;
using LocalBuka.Domain.Entities;

namespace LocalBuka.Application.Contracts.Repositories;

public interface IReviewRepository
{
    Task<List<ReviewDto>> ListAsync(Guid restaurantId, int page, CancellationToken ct);
    Task AddAsync(Review review, CancellationToken ct);
}
