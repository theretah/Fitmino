namespace Fitmino.Application.DTOs;

public sealed record ProfileCalculationsDTO(
    decimal HealthyMinWeight,
    decimal HealthyMaxWeight,
    int RestingCalories,
    int MaintenanceCalories,
    int ProteinLowGrams,
    int ProteinHighGrams
);
