using System.ComponentModel.DataAnnotations;

namespace Fitmino.Application.DTOs;

public sealed record NutritionDTO(
    [Required, MaxLength(100)] string Calories,
    [Required, MaxLength(100)] string Protein,
    [Required, MaxLength(1000)] string Recovery,
    [Required, MaxLength(2000)] string Advice
);
