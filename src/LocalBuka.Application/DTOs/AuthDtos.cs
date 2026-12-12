using System.ComponentModel.DataAnnotations;

namespace LocalBuka.Application.DTOs;

public record RegisterRequest(
    [Required, StringLength(100)] string FullName,
    [Required, EmailAddress, StringLength(200)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required, StringLength(100)] string Password);

public record AuthResponse(string Token, Guid UserId, string FullName);
