using System.Text.Json.Nodes;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Mappings;

namespace Fitmino.Infrastructure.Ai.Agent.Tools;

public sealed class GetSavedPlansTool(IUnitOfWork unit) : IAgentTool
{
    public string Name => "GetSavedPlans";

    public string Description =>
        "List the user's saved workout plans (newest first). Pass planId to get one plan in full, including its exercises.";

    public JsonObject Parameters =>
        ToolSchema.Object(
            new JsonObject
            {
                ["planId"] = ToolSchema.Str("Id of a saved plan to fetch in full."),
                ["limit"] = ToolSchema.Int("How many plans to list (default 5).", 1, 10),
            }
        );

    public async Task<object> ExecuteAsync(
        ToolArgs args,
        AgentToolContext ctx,
        CancellationToken ct
    )
    {
        if (args.GuidVal("planId") is { } id)
        {
            var plan =
                await unit.WorkoutPlan.GetByIdAsync(ctx.User.Id, id, ct)
                ?? throw new AgentToolException("No saved plan with that id.");
            return plan.ToDto();
        }

        var limit = ToolArgs.InRange("limit", args.Int("limit"), 1, 10) ?? 5;
        var all = await unit.WorkoutPlan.GetAllAsync(ctx.User.Id, ct);
        var plans = all.OrderByDescending(p => p.SavedDate)
            .ThenByDescending(p => p.CreatedAtUtc)
            .Take(limit)
            .Select(p => new
            {
                id = p.Id,
                title = p.PlanTitle,
                focusArea = p.FocusArea,
                durationMinutes = p.DurationMinutes,
                savedDate = p.SavedDate.ToString("yyyy-MM-dd"),
                exercises = p.Exercises.OrderBy(e => e.Order).Select(e => e.Name).ToList(),
            })
            .ToList();

        return new { totalSaved = all.Count, plans };
    }
}
