using Fitmino.Domain.ValueObjects;

namespace Fitmino.Domain.Entities;

public class WorkoutPlan
{
    public WorkoutPlan(
        Guid userId,
        string planTitle,
        string focusArea,
        int durationMinutes,
        int readinessScore,
        string trendAnalysis,
        string warmup,
        NutritionAdvice nutrition,
        DateOnly savedDate
    )
    {
        if (userId == null)
            throw new ArgumentException("User ID is required.", nameof(userId));
        if (string.IsNullOrWhiteSpace(planTitle))
            throw new ArgumentException("Plan title is required.", nameof(planTitle));
        if (durationMinutes is < 15 or > 180)
            throw new ArgumentOutOfRangeException(nameof(durationMinutes));
        if (readinessScore is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(readinessScore));
        UserId = userId;
        PlanTitle = planTitle.Trim();
        FocusArea = focusArea.Trim();
        DurationMinutes = durationMinutes;
        ReadinessScore = readinessScore;
        TrendAnalysis = trendAnalysis;
        Warmup = warmup;
        Nutrition = nutrition ?? throw new ArgumentNullException(nameof(nutrition));
        SavedDate = savedDate;
    }

    private readonly List<Exercise> _exercises = new();

    public Guid Id { get; set; }

    public Guid UserId { get; private set; }
    public string PlanTitle { get; private set; } = default!;
    public string FocusArea { get; private set; } = default!;
    public int DurationMinutes { get; private set; }
    public int ReadinessScore { get; private set; }
    public string TrendAnalysis { get; private set; } = default!;
    public string Warmup { get; private set; } = default!;
    public NutritionAdvice Nutrition { get; private set; } = default!;
    public DateOnly SavedDate { get; private set; }
    public IReadOnlyCollection<Exercise> Exercises => _exercises;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public void AddExercise(
        string name,
        string muscle,
        int sets,
        string reps,
        int restSeconds,
        string intensity,
        string tip
    )
    {
        if (sets is < 1 or > 8)
            throw new ArgumentOutOfRangeException(nameof(sets), "Sets must be between 1 and 8.");
        if (restSeconds is < 20 or > 600)
            throw new ArgumentOutOfRangeException(
                nameof(restSeconds),
                "Rest must be between 20 and 600 seconds."
            );
        if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
            throw new ArgumentException(
                "Exercise name is required and must be at most 200 characters.",
                nameof(name)
            );
        var exercise = new Exercise(
            order: _exercises.Count + 1,
            name: name,
            muscle: muscle,
            sets: sets,
            reps: reps,
            restSeconds: restSeconds,
            intensity: intensity,
            tip: tip
        );
        _exercises.Add(exercise);
    }

    public WorkoutPlan() { }
}
