using Fitmino.Domain.Enums;

namespace Fitmino.Application.DTOs;

public sealed record ChatTurnDTO(ChatRole Role, string Text);
