using Fitmino.Application.DTOs;
using Fitmino.Domain.Entities;

namespace Fitmino.Application.Mappings;

public static class LogDTOMappings
{
    public static LogDTO ToDto(this DailyLog log) =>
        new(
            Id: log.Id,
            Date: log.Date,
            Weight: log.Weight.Kilograms,
            BodyFat: log.BodyFat,
            Sleep: log.SleepHours,
            Energy: log.Energy,
            Soreness: log.Soreness,
            Calories: log.Calories,
            Protein: log.ProteinGrams,
            Notes: log.Notes,
            CreatedAtUtc: log.CreatedAtUtc
        );
}
