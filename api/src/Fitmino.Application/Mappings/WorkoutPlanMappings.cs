using Fitmino.Application.DTOs;
using Fitmino.Domain.Entities;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Application.Mappings;

public static class WorkoutPlanMappings
{
    public static SavedWorkoutPlanDTO ToDto(this WorkoutPlan p) =>
        new(
            Id: p.Id,
            SavedDate: p.SavedDate,
            CreatedAtUtc: p.CreatedAtUtc,
            PlanTitle: p.PlanTitle,
            FocusArea: p.FocusArea,
            DurationMinutes: p.DurationMinutes,
            ReadinessScore: p.ReadinessScore,
            TrendAnalysis: p.TrendAnalysis,
            Warmup: p.Warmup,
            Nutrition: new NutritionDTO(
                p.Nutrition.Calories,
                p.Nutrition.Protein,
                p.Nutrition.Recovery,
                p.Nutrition.Advice
            ),
            Exercises: p.Exercises.OrderBy(e => e.Order)
                .Select(e => new ExerciseDTO(
                    e.Name,
                    e.Muscle,
                    e.Sets,
                    e.Reps,
                    e.RestSeconds,
                    e.Intensity,
                    e.Tip
                ))
                .ToList()
        );

    public static WorkoutPlan ToEntity(
        this GeneratedWorkoutPlanDTO dto,
        Guid userId,
        DateTimeOffset now
    )
    {
        var plan = new WorkoutPlan(
            userId: userId,
            planTitle: dto.PlanTitle.Trim(),
            focusArea: dto.FocusArea.Trim(),
            durationMinutes: dto.DurationMinutes,
            readinessScore: dto.ReadinessScore,
            trendAnalysis: dto.TrendAnalysis,
            warmup: dto.Warmup,
            nutrition: new NutritionAdvice(
                dto.Nutrition.Calories,
                dto.Nutrition.Protein,
                dto.Nutrition.Recovery,
                dto.Nutrition.Advice
            ),
            savedDate: DateOnly.FromDateTime(now.UtcDateTime)
        )
        {
            CreatedAtUtc = now,
        };

        foreach (var e in dto.Exercises)
            plan.AddExercise(
                name: e.Name.Trim(),
                muscle: e.Muscle,
                sets: e.Sets,
                reps: e.Reps,
                restSeconds: e.RestSeconds,
                intensity: e.Intensity,
                tip: e.Tip
            );

        return plan;
    }
}
