using Fitmino.Application.Abstractions.AI;
using Fitmino.Application.DTOs;
using Fitmino.Domain.Entities;

namespace Fitmino.Infrastructure.Ai.Agent;

/// <summary>Everything a tool may use. The user always comes from the authenticated session, never from model arguments.</summary>
public sealed record AgentToolContext(
    User User,
    Guid RequestId,
    Func<
        CoachContext,
        GeneratePlanRequest,
        CancellationToken,
        Task<GeneratedWorkoutPlanDTO>
    > GeneratePlan
);
