using Fitmino.Application.DTOs;
using Fitmino.Domain.Entities;
using Fitmino.Domain.Enums;

namespace Fitmino.Application.Services;

public static class ProfileCalculator
{
    public static ProfileCalculationsDTO Compute(User user, DailyLog? latestLog)
    {
        var heightCm = user.Height.Centimeters;
        var heightM = heightCm / 100m;
        var weight = latestLog?.Weight.Kilograms ?? user.Weight.Kilograms;

        var bmr = Round(
            10m * weight
                + 6.25m * heightCm
                - 5m * user.Age
                + (user.Gender == Gender.Female ? -161m : 5m)
        );
        var multiplier = user.WeeklyDays switch
        {
            1 => 1.25m,
            2 => 1.35m,
            3 => 1.45m,
            4 => 1.55m,
            5 => 1.65m,
            6 => 1.72m,
            7 => 1.78m,
            _ => 1.55m,
        };

        return new ProfileCalculationsDTO(
            HealthyMinWeight: Math.Round(18.5m * heightM * heightM, 1),
            HealthyMaxWeight: Math.Round(24.9m * heightM * heightM, 1),
            RestingCalories: bmr,
            MaintenanceCalories: Round(bmr * multiplier),
            ProteinLowGrams: Round(weight * 1.7m),
            ProteinHighGrams: Round(weight * 2.1m)
        );
    }

    private static int Round(decimal v) => (int)Math.Round(v, MidpointRounding.AwayFromZero);
}
