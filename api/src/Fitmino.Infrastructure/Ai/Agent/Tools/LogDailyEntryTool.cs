using System.Text.Json.Nodes;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Domain.Entities;
using Fitmino.Domain.Enums;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Infrastructure.Ai.Agent.Tools;

/// <summary>Adds a new daily log. Additive, so no confirmation round-trip; values must come from the user.</summary>
public sealed class LogDailyEntryTool(IUnitOfWork unit, TimeProvider clock) : IAgentTool
{
    public string Name => "LogDailyEntry";

    public string Description =>
        "Create the user's daily log for a date. Use only when the user asks to log/record their day, with values THEY gave you. "
        + "Ask for any missing required value; never invent one. Fails if a log already exists for that date (use UpdateDailyLog).";

    public JsonObject Parameters =>
        ToolSchema.Object(
            new JsonObject
            {
                ["date"] = ToolSchema.Str("Log date, yyyy-MM-dd. Defaults to today (UTC)."),
                ["weightKg"] = ToolSchema.Num("Body weight in kg.", 1, 500),
                ["bodyFatPercent"] = ToolSchema.Num(
                    "Body fat percentage, if the user gave it.",
                    0,
                    100
                ),
                ["sleepHours"] = ToolSchema.Num("Hours slept.", 0, 24),
                ["energy"] = ToolSchema.Int("Energy level, 1 (low) to 10 (high).", 1, 10),
                ["soreness"] = ToolSchema.Str("Muscle soreness.", "Low", "Medium", "High"),
                ["calories"] = ToolSchema.Int("Calories eaten.", 0, 20000),
                ["proteinGrams"] = ToolSchema.Int("Protein eaten in grams.", 0, 1000),
                ["notes"] = ToolSchema.Str("Optional short note (max 1000 chars)."),
            },
            "weightKg",
            "sleepHours",
            "energy",
            "soreness",
            "calories",
            "proteinGrams"
        );

    public async Task<object> ExecuteAsync(
        ToolArgs args,
        AgentToolContext ctx,
        CancellationToken ct
    )
    {
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var date = args.DateVal("date") ?? today;
        if (date > today.AddDays(1) || date < today.AddYears(-3))
            throw new AgentToolException(
                "'date' must not be in the future or more than 3 years old."
            );

        var weight = ToolArgs
            .InRange("weightKg", ToolArgs.Required("weightKg", args.Dec("weightKg")), 1m, 500m)!
            .Value;
        var bodyFat = ToolArgs.InRange("bodyFatPercent", args.Dec("bodyFatPercent"), 0m, 100m);
        var sleep = ToolArgs
            .InRange(
                "sleepHours",
                ToolArgs.Required("sleepHours", args.Dec("sleepHours")),
                0m,
                24m
            )!
            .Value;
        var energy = ToolArgs
            .InRange("energy", ToolArgs.Required("energy", args.Int("energy")), 1, 10)!
            .Value;
        var soreness = ToolArgs.Required("soreness", args.EnumVal<SorenessLevel>("soreness"));
        var calories = ToolArgs
            .InRange("calories", ToolArgs.Required("calories", args.Int("calories")), 0, 20000)!
            .Value;
        var protein = ToolArgs
            .InRange(
                "proteinGrams",
                ToolArgs.Required("proteinGrams", args.Int("proteinGrams")),
                0,
                1000
            )!
            .Value;
        var notes = args.Str("notes");
        if (notes is { Length: > 1000 })
            throw new AgentToolException("'notes' must be at most 1000 characters.");

        if (await unit.DailyLog.ExistsOnDateAsync(ctx.User.Id, date, null, ct))
            throw new AgentToolException(
                $"A log for {date:yyyy-MM-dd} already exists. Use UpdateDailyLog to change it."
            );

        var log = new DailyLog
        {
            UserId = ctx.User.Id,
            Date = date,
            CreatedAtUtc = clock.GetUtcNow(),
            Weight = Weight.FromKilograms(weight),
            BodyFat = bodyFat,
            SleepHours = sleep,
            Energy = energy,
            Soreness = soreness,
            Calories = calories,
            ProteinGrams = protein,
            Notes = notes,
        };

        await unit.DailyLog.AddAsync(log, ct);
        await unit.SaveChangesAsync(ct);
        return new { logged = true, log = LogProjection.View(log) };
    }
}
