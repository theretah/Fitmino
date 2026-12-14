using System.Text.Json.Nodes;
using Fitmino.Application.Abstractions.Data;

namespace Fitmino.Infrastructure.Ai.Agent.Tools;

public sealed class GetRecentLogsTool(IUnitOfWork unit, TimeProvider clock) : IAgentTool
{
    public string Name => "GetRecentLogs";

    public string Description =>
        "Get the user's daily logs (weight, body fat, sleep, energy, soreness, calories, protein, notes), newest first. "
        + "Use it for any question about their history or trends beyond the last two weeks.";

    public JsonObject Parameters =>
        ToolSchema.Object(
            new JsonObject
            {
                ["days"] = ToolSchema.Int("How many days back to look (default 14).", 1, 365),
                ["limit"] = ToolSchema.Int("Maximum number of logs to return (default 30).", 1, 60),
            }
        );

    public async Task<object> ExecuteAsync(
        ToolArgs args,
        AgentToolContext ctx,
        CancellationToken ct
    )
    {
        var days = ToolArgs.InRange("days", args.Int("days"), 1, 365) ?? 14;
        var limit = ToolArgs.InRange("limit", args.Int("limit"), 1, 60) ?? 30;
        var cutoff = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime).AddDays(-days);

        var all = await unit.DailyLog.GetAllAsync(ctx.User.Id, ct);
        var logs = all.Where(l => l.Date >= cutoff).Take(limit).Select(LogProjection.View).ToList();

        return new
        {
            returned = logs.Count,
            totalLogsEver = all.Count,
            logs,
        };
    }
}
