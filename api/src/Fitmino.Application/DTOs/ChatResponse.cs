namespace Fitmino.Application.DTOs;

public sealed record ChatResponse(ChatMessageDTO UserMessage, ChatMessageDTO Reply);
