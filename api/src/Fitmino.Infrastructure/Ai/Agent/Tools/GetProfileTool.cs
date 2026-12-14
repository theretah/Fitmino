using System.Text.Json.Nodes;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Services;

namespace Fitmino.Infrastructure.Ai.Agent.Tools;

public sealed class GetProfileTool(IUnitOfWork unit) : IAgentTool
{
    public string Name => "GetProfile";

    public string Description =>
        "Get the user's profile (age, gender, height, weight, target weight, training level, equipment, weekly training days) "
        + "plus calculated BMR, maintenance calories, healthy weight range and protein range.";

    public JsonObject Parameters => ToolSchema.Object(new JsonObject());

    public async Task<object> ExecuteAsync(
        ToolArgs args,
        AgentToolContext ctx,
        CancellationToken ct
    )
    {
        var u = ctx.User;
        var latest = (await unit.DailyLog.GetRecentAsync(u.Id, 1, ct)).FirstOrDefault();
        return new
        {
            name = u.Name,
            age = u.Age,
            gender = u.Gender,
            heightCm = u.Height.Centimeters,
            profileWeightKg = u.Weight.Kilograms,
            targetWeightKg = u.TargetWeight.Kilograms,
            level = u.Level,
            equipment = u.Equipment,
            weeklyTrainingDays = u.WeeklyDays,
            calculations = ProfileCalculator.Compute(u, latest),
        };
    }
}
