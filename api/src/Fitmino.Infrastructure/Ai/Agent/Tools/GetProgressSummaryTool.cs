using System.Text.Json.Nodes;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Services;

namespace Fitmino.Infrastructure.Ai.Agent.Tools;

public sealed class GetProgressSummaryTool(IUnitOfWork unit) : IAgentTool
{
    public string Name => "GetProgressSummary";

    public string Description =>
        "Get the user's progress: current weight, change since the first log, remaining distance to target weight, BMI, "
        + "recovery score, 7-day averages and a last-7-days vs previous-7-days trend.";

    public JsonObject Parameters => ToolSchema.Object(new JsonObject());

    public async Task<object> ExecuteAsync(
        ToolArgs args,
        AgentToolContext ctx,
        CancellationToken ct
    )
    {
        var logs = await unit.DailyLog.GetAllAsync(ctx.User.Id, ct);
        if (logs.Count == 0)
            return new { hasData = false, message = "The user has no logs yet." };

        var summary = DashboardSummaryCalculator.Compute(logs, ctx.User);
        var last7 = logs.Take(7).ToList();
        var prev7 = logs.Skip(7).Take(7).ToList();

        object? trend =
            prev7.Count == 0
                ? null
                : new
                {
                    avgWeightLast7 = Math.Round(last7.Average(l => l.Weight.Kilograms), 2),
                    avgWeightPrev7 = Math.Round(prev7.Average(l => l.Weight.Kilograms), 2),
                    avgCaloriesLast7 = Math.Round(last7.Average(l => (decimal)l.Calories)),
                    avgCaloriesPrev7 = Math.Round(prev7.Average(l => (decimal)l.Calories)),
                    avgSleepLast7 = Math.Round(last7.Average(l => l.SleepHours), 1),
                    avgSleepPrev7 = Math.Round(prev7.Average(l => l.SleepHours), 1),
                };

        return new
        {
            hasData = true,
            targetWeightKg = ctx.User.TargetWeight.Kilograms,
            firstLogDate = logs[^1].Date.ToString("yyyy-MM-dd"),
            latestLogDate = logs[0].Date.ToString("yyyy-MM-dd"),
            summary,
            weeklyTrend = trend,
        };
    }
}
