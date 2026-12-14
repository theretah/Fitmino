namespace Fitmino.Application.DTOs;

public sealed record WeightDeltaDTO(WeightDeltaKind Kind, decimal? Diff, bool? Good);
