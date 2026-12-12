using LocalBuka.Application.DTOs;
using LocalBuka.Application.Features.Restaurants;
using Microsoft.AspNetCore.Mvc;

namespace LocalBuka.API.Controllers;

[ApiController, Route("api/restaurants")]
public class RestaurantsController(RestaurantService service) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<RestaurantDto>> Search([FromQuery] RestaurantQuery query, CancellationToken ct) =>
        service.SearchAsync(query, ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RestaurantDto>> Get(Guid id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } r ? r : NotFound();
}
