using System.ComponentModel.DataAnnotations;
using Fitmino.Domain.Enums;

namespace Fitmino.Application.DTOs;

public sealed record LogDTO(
    Guid Id,
    DateOnly Date,
    decimal Weight,
    decimal? BodyFat,
    decimal Sleep,
    int Energy,
    [EnumDataType(typeof(SorenessLevel))] SorenessLevel Soreness,
    int Calories,
    int Protein,
    string? Notes,
    DateTimeOffset CreatedAtUtc
);
