using LocalBuka.Application.DTOs;
using LocalBuka.Application.Features.Auth;
using Microsoft.AspNetCore.Mvc;

namespace LocalBuka.API.Controllers;

[ApiController, Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken ct) =>
        StatusCode(201, await auth.RegisterAsync(request, ct));

    [HttpPost("login")]
    public Task<AuthResponse> Login(LoginRequest request, CancellationToken ct) =>
        auth.LoginAsync(request, ct);
}
