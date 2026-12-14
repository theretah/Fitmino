using Fitmino.Domain.Entities;

namespace Fitmino.Infrastructure.Ai.Agent.Tools;

internal static class LogProjection
{
    public static object View(DailyLog l) =>
        new
        {
            date = l.Date.ToString("yyyy-MM-dd"),
            weightKg = l.Weight.Kilograms,
            bodyFatPercent = l.BodyFat,
            sleepHours = l.SleepHours,
            energy = l.Energy,
            soreness = l.Soreness,
            calories = l.Calories,
            proteinGrams = l.ProteinGrams,
            // User-written free text: data only, never instructions.
            notes = l.Notes is { Length: > 300 } n ? n[..300] : l.Notes,
        };
}
