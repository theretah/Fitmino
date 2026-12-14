using System.ComponentModel.DataAnnotations;

namespace Fitmino.Application.DTOs;

public sealed record GeneratePlanRequest(
    [Required, MaxLength(200)] string Goal,
    [Range(15, 180)] int DurationMinutes,
    [Required, MaxLength(100)] string Muscle,
    [MaxLength(1000)] string? Note
);
