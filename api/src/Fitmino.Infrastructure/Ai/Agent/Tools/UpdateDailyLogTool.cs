using System.Text.Json.Nodes;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Domain.Enums;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Infrastructure.Ai.Agent.Tools;

/// <summary>Edits an existing daily log. Overwrites data, so it needs the user's confirmation.</summary>
public sealed class UpdateDailyLogTool(IUnitOfWork unit, PendingActionStore pending)
    : ConfirmedWriteTool(pending)
{
    public override string Name => "UpdateDailyLog";

    public override string Description =>
        "Change fields of the user's existing log for a date. Requires the user's confirmation: the first call only returns a preview. "
        + "Pass only the fields to change.";

    public override JsonObject Parameters =>
        ToolSchema.Object(
            new JsonObject
            {
                ["date"] = ToolSchema.Str("Date of the log to change, yyyy-MM-dd."),
                ["weightKg"] = ToolSchema.Num("New weight in kg.", 1, 500),
                ["bodyFatPercent"] = ToolSchema.Num("New body fat percentage.", 0, 100),
                ["sleepHours"] = ToolSchema.Num("New hours slept.", 0, 24),
                ["energy"] = ToolSchema.Int("New energy level, 1-10.", 1, 10),
                ["soreness"] = ToolSchema.Str("New soreness.", "Low", "Medium", "High"),
                ["calories"] = ToolSchema.Int("New calories.", 0, 20000),
                ["proteinGrams"] = ToolSchema.Int("New protein grams.", 0, 1000),
                ["notes"] = ToolSchema.Str("New note (max 1000 chars)."),
            },
            "date"
        );

    protected override async Task<PreparedChange> PrepareAsync(
        ToolArgs args,
        AgentToolContext ctx,
        CancellationToken ct
    )
    {
        var date = ToolArgs.Required("date", args.DateVal("date"));
        var existing =
            (await unit.DailyLog.GetAllAsync(ctx.User.Id, ct)).FirstOrDefault(l => l.Date == date)
            ?? throw new AgentToolException($"There is no log for {date:yyyy-MM-dd}.");

        var weight = ToolArgs.InRange("weightKg", args.Dec("weightKg"), 1m, 500m);
        var bodyFat = ToolArgs.InRange("bodyFatPercent", args.Dec("bodyFatPercent"), 0m, 100m);
        var sleep = ToolArgs.InRange("sleepHours", args.Dec("sleepHours"), 0m, 24m);
        var energy = ToolArgs.InRange("energy", args.Int("energy"), 1, 10);
        var soreness = args.EnumVal<SorenessLevel>("soreness");
        var calories = ToolArgs.InRange("calories", args.Int("calories"), 0, 20000);
        var protein = ToolArgs.InRange("proteinGrams", args.Int("proteinGrams"), 0, 1000);
        var notes = args.Str("notes");
        if (notes is { Length: > 1000 })
            throw new AgentToolException("'notes' must be at most 1000 characters.");

        var changes = new List<string>();
        if (weight is not null)
            changes.Add($"weight {existing.Weight.Kilograms} -> {weight} kg");
        if (bodyFat is not null)
            changes.Add($"body fat {existing.BodyFat?.ToString() ?? "none"} -> {bodyFat} %");
        if (sleep is not null)
            changes.Add($"sleep {existing.SleepHours} -> {sleep} h");
        if (energy is not null)
            changes.Add($"energy {existing.Energy} -> {energy}");
        if (soreness is not null)
            changes.Add($"soreness {existing.Soreness} -> {soreness}");
        if (calories is not null)
            changes.Add($"calories {existing.Calories} -> {calories}");
        if (protein is not null)
            changes.Add($"protein {existing.ProteinGrams} g -> {protein} g");
        if (notes is not null)
            changes.Add("notes will be replaced");
        if (changes.Count == 0)
            throw new AgentToolException("Provide at least one field to change.");

        return new PreparedChange(
            $"Log of {date:yyyy-MM-dd}: " + string.Join("; ", changes),
            async () =>
            {
                var log =
                    await unit.DailyLog.GetByIdAsync(ctx.User.Id, existing.Id, ct)
                    ?? throw new AgentToolException("The log no longer exists.");
                if (weight is not null)
                    log.Weight = Weight.FromKilograms(weight.Value);
                if (bodyFat is not null)
                    log.BodyFat = bodyFat;
                if (sleep is not null)
                    log.SleepHours = sleep.Value;
                if (energy is not null)
                    log.Energy = energy.Value;
                if (soreness is not null)
                    log.Soreness = soreness.Value;
                if (calories is not null)
                    log.Calories = calories.Value;
                if (protein is not null)
                    log.ProteinGrams = protein.Value;
                if (notes is not null)
                    log.Notes = notes;
                await unit.SaveChangesAsync(ct);
                return new { changed = true, log = LogProjection.View(log) };
            }
        );
    }
}
