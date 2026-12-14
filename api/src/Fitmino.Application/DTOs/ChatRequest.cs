using System.ComponentModel.DataAnnotations;

namespace Fitmino.Application.DTOs;

public sealed record ChatRequest([Required, MinLength(1), MaxLength(2000)] string Message);
