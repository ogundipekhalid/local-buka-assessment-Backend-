using LocalBuka.Application.DTOs;
using LocalBuka.Application.Features.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalBuka.API.Controllers;

[ApiController, Route("api/restaurants/{id:guid}/reviews")]
public class ReviewsController(ReviewService reviews) : ControllerBase
{
    [HttpGet]
    public Task<List<ReviewDto>> List(Guid id, CancellationToken ct, [FromQuery] int page = 1) =>
        reviews.ListAsync(id, page, ct);

    [HttpPost, Authorize]
    public async Task<ActionResult<ReviewDto>> Add(Guid id, ReviewRequest request, CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var userId))
            return Unauthorized();

        return StatusCode(201, await reviews.AddAsync(id, userId, request, ct));
    }
}
