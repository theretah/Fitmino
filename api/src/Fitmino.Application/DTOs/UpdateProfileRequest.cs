using System.ComponentModel.DataAnnotations;
using Fitmino.Domain.Enums;

namespace Fitmino.Application.DTOs;

public sealed record UpdateProfileRequest(
    [Required, MinLength(1), MaxLength(100)] string Name,
    [Range(13, 100)] int Age,
    [EnumDataType(typeof(Gender))] Gender Gender,
    [Range(typeof(decimal), "50", "260")] decimal Height,
    [Range(typeof(decimal), "1", "500")] decimal Weight,
    [Range(typeof(decimal), "1", "500")] decimal TargetWeight,
    [EnumDataType(typeof(TrainingLevel))] TrainingLevel Level,
    [EnumDataType(typeof(Equipment))] Equipment Equipment,
    [Range(1, 7)] int WeeklyDays
);
