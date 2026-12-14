namespace Fitmino.Application.DTOs;

public sealed record SavedWorkoutPlanDTO(
    Guid Id,
    DateOnly SavedDate,
    DateTimeOffset CreatedAtUtc,
    string PlanTitle,
    string FocusArea,
    int DurationMinutes,
    int ReadinessScore,
    string TrendAnalysis,
    string Warmup,
    NutritionDTO Nutrition,
    IReadOnlyList<ExerciseDTO> Exercises
);
