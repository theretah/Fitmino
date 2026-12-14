using Fitmino.Application.DTOs;
using Fitmino.Domain.Entities;
using Fitmino.Domain.Enums;

namespace Fitmino.Application.Services;

public static class DashboardSummaryCalculator
{
    public static DashboardSummaryDTO? Compute(
        IReadOnlyList<DailyLog> logsNewestFirst,
        User profile
    )
    {
        if (logsNewestFirst.Count == 0)
            return null;

        var latest = logsNewestFirst[0];
        var prev = logsNewestFirst.Count > 1 ? logsNewestFirst[1] : null;
        var oldest = logsNewestFirst[^1];

        var cur = latest.Weight.Kilograms;
        var target = profile.TargetWeight.Kilograms;
        var heightM = profile.Height.Centimeters / 100m;

        WeightDeltaDTO delta;
        if (prev is null)
        {
            delta = new WeightDeltaDTO(WeightDeltaKind.First, null, null);
        }
        else
        {
            var prevW = prev.Weight.Kilograms;
            var diff = cur - prevW;
            if (Math.Abs(diff) < 0.05m)
                delta = new WeightDeltaDTO(WeightDeltaKind.Flat, null, null);
            else
            {
                var good = (target < prevW && diff < 0) || (target > prevW && diff > 0);
                delta = new WeightDeltaDTO(WeightDeltaKind.Change, Math.Round(diff, 2), good);
            }
        }

        var remaining = Math.Abs(cur - target);
        var span = Math.Abs(oldest.Weight.Kilograms - target);
        var progress =
            remaining <= 0.2m ? 100
            : span > 0.2m
                ? Math.Clamp(
                    (int)
                        Math.Round((span - remaining) / span * 100m, MidpointRounding.AwayFromZero),
                    5,
                    100
                )
            : 50;

        var bmi = cur / (heightM * heightM);
        var bmiCategory =
            bmi < 18.5m ? BmiCategory.Underweight
            : bmi < 25m ? BmiCategory.Normal
            : bmi < 30m ? BmiCategory.Overweight
            : BmiCategory.Obese;

        var last7 = logsNewestFirst.Take(7).ToList();
        var avgSleep = last7.Average(x => x.SleepHours);
        var avgEnergy = last7.Average(x => (decimal)x.Energy);
        var penalty = latest.Soreness switch
        {
            SorenessLevel.High => 14m,
            SorenessLevel.Medium => 6m,
            _ => 0m,
        };
        var recovery = Math.Clamp(
            (int)
                Math.Round(
                    Math.Min(avgSleep, 8.5m) / 8.5m * 48m + avgEnergy / 10m * 52m - penalty,
                    MidpointRounding.AwayFromZero
                ),
            20,
            100
        );
        var recoveryLevel =
            recovery >= 75 ? RecoveryLevel.High
            : recovery >= 55 ? RecoveryLevel.Moderate
            : RecoveryLevel.Low;

        return new DashboardSummaryDTO(
            CurrentWeight: cur,
            BodyFat: latest.BodyFat,
            Delta: delta,
            RemainingKg: Math.Round(remaining, 2),
            ProgressPercent: progress,
            Bmi: Math.Round(bmi, 1),
            BmiCategory: bmiCategory,
            RecoveryScore: recovery,
            RecoveryLevel: recoveryLevel,
            AvgSleep: Math.Round(avgSleep, 1),
            AvgEnergy: Math.Round(avgEnergy, 1),
            TotalChangeKg: Math.Round(cur - oldest.Weight.Kilograms, 2),
            LogCount: logsNewestFirst.Count
        );
    }
}
