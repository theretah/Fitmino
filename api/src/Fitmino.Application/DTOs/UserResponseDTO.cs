using Fitmino.Domain.Enums;

namespace Fitmino.Application.DTOs;

public sealed record UserResponseDTO(
    Guid Id,
    string Username,
    string Name,
    int Age,
    Gender Gender,
    decimal Height,
    decimal Weight,
    decimal TargetWeight,
    TrainingLevel Level,
    Equipment Equipment,
    int WeeklyDays
);
