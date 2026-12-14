using System.ComponentModel.DataAnnotations;
using Fitmino.Domain.Enums;

namespace Fitmino.Application.DTOs;

public sealed record SaveLogRequest(
    DateOnly Date,
    [Range(typeof(decimal), "1", "500")] decimal Weight,
    [Range(typeof(decimal), "0", "100")] decimal? BodyFat,
    [Range(typeof(decimal), "0", "24")] decimal Sleep,
    [Range(1, 10)] int Energy,
    [EnumDataType(typeof(SorenessLevel))] SorenessLevel Soreness,
    [Range(0, 20000)] int Calories,
    [Range(0, 1000)] int Protein,
    [MaxLength(1000)] string? Notes
);
