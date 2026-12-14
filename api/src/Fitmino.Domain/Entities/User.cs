using Fitmino.Domain.Enums;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public Gender Gender { get; set; }
    public Height Height { get; set; }
    public Weight Weight { get; set; }
    public Weight TargetWeight { get; set; }
    public TrainingLevel Level { get; set; }
    public Equipment Equipment { get; set; }
    public int WeeklyDays { get; set; }

    public IEnumerable<DailyLog> DailyLogs { get; set; }

    public string PasswordHash { get; set; }

    public User() { }
}
