using System.ComponentModel.DataAnnotations;

namespace Fitmino.Application.DTOs;

public sealed record ExerciseDTO(
    [Required, MaxLength(200)] string Name,
    [Required, MaxLength(100)] string Muscle,
    [Range(1, 8)] int Sets,
    [Required, MaxLength(100)] string Reps,
    [Range(20, 600)] int RestSeconds,
    [Required, MaxLength(100)] string Intensity,
    [Required, MaxLength(2000)] string Tip
);
