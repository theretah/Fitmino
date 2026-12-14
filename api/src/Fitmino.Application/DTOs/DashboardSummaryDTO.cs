namespace Fitmino.Application.DTOs;

public sealed record DashboardSummaryDTO(
    decimal CurrentWeight,
    decimal? BodyFat,
    WeightDeltaDTO Delta,
    decimal RemainingKg,
    int ProgressPercent,
    decimal Bmi,
    BmiCategory BmiCategory,
    int RecoveryScore,
    RecoveryLevel RecoveryLevel,
    decimal AvgSleep,
    decimal AvgEnergy,
    decimal TotalChangeKg,
    int LogCount
);
