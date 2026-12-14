using Fitmino.Domain.Enums;

namespace Fitmino.Application.DTOs;

public sealed record ChatMessageDTO(long Id, ChatRole Role, string Content, DateTime CreatedAtUtc);
