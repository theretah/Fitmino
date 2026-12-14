using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Fitmino.Application.Abstractions.AI;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Messaging;
using Fitmino.Domain.Entities;
using Fitmino.Domain.ValueObjects;
using Microsoft.Extensions.Caching.Memory;

namespace Fitmino.Application.UseCases.Plans.Commands;

public sealed record GenerateWorkoutPlanCommand(GeneratePlanRequest Data)
    : ICommand<GeneratedWorkoutPlanDTO>;

public sealed class GenerateWorkoutPlanCommandHandler(
    ICurrentUser _currentUser,
    IUnitOfWork _unit,
    IAiCoachService _coach,
    IMemoryCache _cache
) : ICommandHandler<GenerateWorkoutPlanCommand, GeneratedWorkoutPlanDTO>
{
    private static string CreateCacheKey(Guid userId, GeneratePlanRequest request)
    {
        var json = JsonSerializer.Serialize(request);

        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));

        return $"WorkoutPlan:{userId}:{hash}";
    }

    public async Task<Result<GeneratedWorkoutPlanDTO>> Handle(
        GenerateWorkoutPlanCommand command,
        CancellationToken ct
    )
    {
        var d = command.Data;
        var userId = _currentUser.Id;

        var normalizedNote = d.Note?.Trim();

        var cacheKey = CreateCacheKey(userId, d with { Note = normalizedNote });

        if (_cache.TryGetValue(cacheKey, out GeneratedWorkoutPlanDTO? cached))
            return cached!;

        var user = await _unit.User.GetByIdAsync(userId, ct);
        if (user == null)
            return new Error("User not found");

        var recent = await _unit.DailyLog.GetRecentAsync(userId, 14, ct);

        var context = new CoachContext(user, recent);

        var plan = await _coach.GeneratePlanAsync(context, d with { Note = normalizedNote }, ct);

        var exercises = (plan.Exercises ?? [])
            .Select(e =>
                e with
                {
                    Sets = Math.Clamp(e.Sets <= 0 ? 3 : e.Sets, 1, 8),
                    RestSeconds = Math.Clamp(e.RestSeconds <= 0 ? 90 : e.RestSeconds, 20, 240),
                }
            )
            .Take(20)
            .ToList();

        var result = plan with
        {
            DurationMinutes = Math.Clamp(plan.DurationMinutes, 15, 180),
            ReadinessScore = Math.Clamp(plan.ReadinessScore, 0, 100),
            Exercises = exercises,
        };

        var n = plan.Nutrition;
        await _unit.WorkoutPlan.AddAsync(
            new WorkoutPlan(
                _currentUser.Id,
                plan.PlanTitle,
                plan.FocusArea,
                plan.DurationMinutes,
                plan.ReadinessScore,
                plan.TrendAnalysis,
                plan.Warmup,
                new NutritionAdvice
                {
                    Advice = n.Advice,
                    Calories = n.Calories,
                    Protein = n.Protein,
                    Recovery = n.Recovery,
                },
                DateOnly.FromDateTime(DateTime.Now)
            ),
            ct
        );

        await _unit.SaveChangesAsync(ct);

        _cache.Set(
            cacheKey,
            result,
            new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
                SlidingExpiration = TimeSpan.FromHours(1),
            }
        );

        return result;
    }
}
