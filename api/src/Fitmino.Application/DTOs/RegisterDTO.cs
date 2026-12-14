using System.ComponentModel.DataAnnotations;
using Fitmino.Domain.Enums;

namespace Fitmino.Application.DTOs;

public sealed record RegisterDTO(
    [Required, RegularExpression("^[a-z0-9]{3,32}$")] string Username,
    [Required, MinLength(8), MaxLength(128)] string Password,
    [Required, MinLength(1), MaxLength(100)] string Name,
    [Range(13, 100)] int Age,
    [EnumDataType(typeof(Gender))] Gender Gender,
    [Range(typeof(decimal), "50", "260")] decimal Height,
    [Range(typeof(decimal), "1", "500")] decimal Weight,
    [EnumDataType(typeof(Equipment))] Equipment Equipment,
    [Range(typeof(decimal), "1", "500")] decimal TargetWeight,
    [Range(1, 7)] int WeeklyDays,
    [EnumDataType(typeof(TrainingLevel))] TrainingLevel TrainingLevel
);
