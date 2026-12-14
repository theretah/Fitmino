using Fitmino.Domain.Enums;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Domain.Entities;

public class DailyLog
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public DateOnly Date { get; set; }
    public Weight Weight { get; set; } = default!;
    public decimal? BodyFat { get; set; }
    public decimal SleepHours { get; set; }
    public int Energy { get; set; } // 1..10
    public SorenessLevel Soreness { get; set; }
    public int Calories { get; set; }
    public int ProteinGrams { get; set; }
    public string? Notes { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DailyLog() { }
}
