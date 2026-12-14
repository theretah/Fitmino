using System.Text.Json.Nodes;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Domain.Enums;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Infrastructure.Ai.Agent.Tools;

/// <summary>Changes goal-related profile settings. Needs the user's confirmation.</summary>
public sealed class UpdateProfileSettingsTool(IUnitOfWork unit, PendingActionStore pending)
    : ConfirmedWriteTool(pending)
{
    public override string Name => "UpdateProfileSettings";

    public override string Description =>
        "Change the user's target weight, weekly training days, training level or equipment. Requires the user's confirmation: "
        + "the first call only returns a preview. Pass only the fields to change.";

    public override JsonObject Parameters =>
        ToolSchema.Object(
            new JsonObject
            {
                ["targetWeightKg"] = ToolSchema.Num("New target weight in kg.", 1, 500),
                ["weeklyDays"] = ToolSchema.Int("Training days per week.", 1, 7),
                ["level"] = ToolSchema.Str(
                    "Training level.",
                    "Beginner",
                    "Intermediate",
                    "Advanced"
                ),
                ["equipment"] = ToolSchema.Str(
                    "Available equipment.",
                    "FullGym",
                    "HomeDumbbells",
                    "BodyweightOnly"
                ),
            }
        );

    protected override Task<PreparedChange> PrepareAsync(
        ToolArgs args,
        AgentToolContext ctx,
        CancellationToken ct
    )
    {
        var target = ToolArgs.InRange("targetWeightKg", args.Dec("targetWeightKg"), 1m, 500m);
        var days = ToolArgs.InRange("weeklyDays", args.Int("weeklyDays"), 1, 7);
        var level = args.EnumVal<TrainingLevel>("level");
        var equipment = args.EnumVal<Equipment>("equipment");

        var u = ctx.User;
        var changes = new List<string>();
        if (target is not null)
            changes.Add($"target weight {u.TargetWeight.Kilograms} -> {target} kg");
        if (days is not null)
            changes.Add($"weekly training days {u.WeeklyDays} -> {days}");
        if (level is not null)
            changes.Add($"level {u.Level} -> {level}");
        if (equipment is not null)
            changes.Add($"equipment {u.Equipment} -> {equipment}");
        if (changes.Count == 0)
            throw new AgentToolException("Provide at least one setting to change.");

        return Task.FromResult(
            new PreparedChange(
                "Profile: " + string.Join("; ", changes),
                async () =>
                {
                    // ctx.User is the tracked entity loaded for this request.
                    if (target is not null)
                        u.TargetWeight = Weight.FromKilograms(target.Value);
                    if (days is not null)
                        u.WeeklyDays = days.Value;
                    if (level is not null)
                        u.Level = level.Value;
                    if (equipment is not null)
                        u.Equipment = equipment.Value;
                    await unit.SaveChangesAsync(ct);
                    return new
                    {
                        changed = true,
                        targetWeightKg = u.TargetWeight.Kilograms,
                        weeklyDays = u.WeeklyDays,
                        level = u.Level,
                        equipment = u.Equipment,
                    };
                }
            )
        );
    }
}
