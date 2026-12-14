using Fitmino.Application.DTOs;
using Fitmino.Domain.Entities;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Application.Abstractions.AI;

public sealed record CoachContext(User User, IReadOnlyList<DailyLog> RecentLogs);

public sealed record CoachReply(string Text, AiUsage? Usage);

public interface IAiCoachService
{
    Task<GeneratedWorkoutPlanDTO> GeneratePlanAsync(
        CoachContext context,
        GeneratePlanRequest preferences,
        CancellationToken ct = default
    );

    Task<CoachReply> ChatAsync(
        IReadOnlyList<ChatTurnDTO> history,
        CoachContext context,
        CancellationToken ct = default
    );
}
