using System.ComponentModel.DataAnnotations;

namespace LocalBuka.Application.DTOs;

public record ReviewRequest(
    [Required, Range(1, 5)] int? Rating,
    [Required, StringLength(1000)] string Comment);

public record ReviewDto(Guid Id, string Author, int Rating, string Comment, DateTime CreatedAt);
