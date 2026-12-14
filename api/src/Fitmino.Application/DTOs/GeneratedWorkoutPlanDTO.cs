using System.ComponentModel.DataAnnotations;

namespace Fitmino.Application.DTOs;

public sealed record GeneratedWorkoutPlanDTO(
    [Required, MaxLength(200)] string PlanTitle,
    [Required, MaxLength(200)] string FocusArea,
    [Range(15, 180)] int DurationMinutes,
    [Range(0, 100)] int ReadinessScore,
    [Required, MaxLength(4000)] string TrendAnalysis,
    [Required, MaxLength(4000)] string Warmup,
    [Required] NutritionDTO Nutrition,
    [Required, MinLength(1), MaxLength(20)] IReadOnlyList<ExerciseDTO> Exercises
);
