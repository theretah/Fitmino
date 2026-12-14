using System.Text.Json.Nodes;
using Fitmino.Application.Abstractions;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Mappings;

namespace Fitmino.Infrastructure.Ai.Agent.Tools;

public sealed class SavePlanTool(IUnitOfWork unit, GeneratedPlanStore store, TimeProvider clock)
    : IAgentTool
{
    public string Name => "SavePlan";

    public string Description =>
        "Save a plan previously produced by GenerateWorkoutPlan to the user's saved plans. Call only when the user asks to save it. "
        + "Without planId the most recently generated plan is saved. Generated plans expire after 2 hours.";

    public JsonObject Parameters =>
        ToolSchema.Object(
            new JsonObject
            {
                ["planId"] = ToolSchema.Str("planId returned by GenerateWorkoutPlan (optional)."),
            }
        );

    public async Task<object> ExecuteAsync(
        ToolArgs args,
        AgentToolContext ctx,
        CancellationToken ct
    )
    {
        var plan =
            store.TryGet(ctx.User.Id, args.GuidVal("planId"), out var generatedId)
            ?? throw new AgentToolException(
                "There is no generated plan to save (none was generated, or it expired). Offer to generate one."
            );

        var entity = plan.ToEntity(ctx.User.Id, clock.GetUtcNow());
        await unit.WorkoutPlan.AddAsync(entity, ct);
        await unit.SaveChangesAsync(ct);
        store.Remove(ctx.User.Id, generatedId);

        return new
        {
            saved = true,
            savedPlanId = entity.Id,
            title = entity.PlanTitle,
        };
    }
}
