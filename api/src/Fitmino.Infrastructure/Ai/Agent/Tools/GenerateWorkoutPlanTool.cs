using System.Text.Json.Nodes;
using Fitmino.Application.Abstractions.AI;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.DTOs;

namespace Fitmino.Infrastructure.Ai.Agent.Tools;

public sealed class GenerateWorkoutPlanTool(IUnitOfWork unit, GeneratedPlanStore store) : IAgentTool
{
    public string Name => "GenerateWorkoutPlan";

    public string Description =>
        "Generate a workout plan from the user's current profile and latest logs. Use only when the user explicitly asks to create or change "
        + "a plan. The plan is NOT saved; call SavePlan if the user wants to keep it.";

    public JsonObject Parameters =>
        ToolSchema.Object(
            new JsonObject
            {
                ["goal"] = ToolSchema.Str("The user's workout goal."),
                ["durationMinutes"] = ToolSchema.Int("Session length in minutes.", 15, 180),
                ["muscle"] = ToolSchema.Str("Target muscle group, or full body."),
                ["note"] = ToolSchema.Str(
                    "Extra constraints from the user (injuries, preferences), if any."
                ),
            },
            "goal",
            "durationMinutes",
            "muscle"
        );

    public async Task<object> ExecuteAsync(
        ToolArgs args,
        AgentToolContext ctx,
        CancellationToken ct
    )
    {
        var goal = args.Str("goal") ?? throw new AgentToolException("'goal' is required.");
        var muscle = args.Str("muscle") ?? throw new AgentToolException("'muscle' is required.");
        var duration = ToolArgs
            .InRange(
                "durationMinutes",
                ToolArgs.Required("durationMinutes", args.Int("durationMinutes")),
                15,
                180
            )!
            .Value;

        // Fresh logs: an earlier tool in this same request may just have written one.
        var logs = await unit.DailyLog.GetRecentAsync(ctx.User.Id, 14, ct);
        var plan = await ctx.GeneratePlan(
            new CoachContext(ctx.User, logs),
            new GeneratePlanRequest(goal, duration, muscle, args.Str("note")),
            ct
        );

        var planId = store.Add(ctx.User.Id, plan);
        return new
        {
            planId,
            saved = false,
            plan,
            hint = "Present the plan to the user and offer to save it. Do not say it is saved.",
        };
    }
}
