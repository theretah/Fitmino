using Fitmino.Application.DTOs;

namespace Fitmino.Infrastructure.Ai.Agent;

/// <summary>Plans produced by GenerateWorkoutPlan wait here (per user) until the user asks to save them.</summary>
public sealed class GeneratedPlanStore(TimeProvider clock)
{
    private static readonly TimeSpan Ttl = TimeSpan.FromHours(2);
    private const int MaxPerUser = 3;

    private readonly object _gate = new();
    private readonly Dictionary<
        Guid,
        List<(Guid Id, GeneratedWorkoutPlanDTO Plan, DateTimeOffset Expires)>
    > _byUser = new();

    public Guid Add(Guid userId, GeneratedWorkoutPlanDTO plan)
    {
        lock (_gate)
        {
            var list = Live(userId);
            var id = Guid.NewGuid();
            list.Add((id, plan, clock.GetUtcNow().Add(Ttl)));
            while (list.Count > MaxPerUser)
                list.RemoveAt(0);
            return id;
        }
    }

    /// <summary>Returns the plan with the given id, or the most recent one when no id is given.</summary>
    public GeneratedWorkoutPlanDTO? TryGet(Guid userId, Guid? planId, out Guid id)
    {
        lock (_gate)
        {
            var list = Live(userId);
            var hit = planId is null
                ? list.Count > 0
                    ? list[^1]
                    : default
                : list.FirstOrDefault(x => x.Id == planId);
            id = hit.Id;
            return hit.Plan;
        }
    }

    public void Remove(Guid userId, Guid id)
    {
        lock (_gate)
            Live(userId).RemoveAll(x => x.Id == id);
    }

    private List<(Guid Id, GeneratedWorkoutPlanDTO Plan, DateTimeOffset Expires)> Live(Guid userId)
    {
        if (!_byUser.TryGetValue(userId, out var list))
            _byUser[userId] = list = [];
        var now = clock.GetUtcNow();
        list.RemoveAll(x => x.Expires <= now);
        return list;
    }
}
