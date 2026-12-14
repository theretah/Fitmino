using Fitmino.Domain.Enums;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Domain.Entities;

public sealed class ChatMessage
{
    public long Id { get; private set; }

    public long ConversationId { get; private set; }

    public ChatRole Role { get; private set; }

    public string Content { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; }

    public AiUsage? Usage { get; private set; }

    private ChatMessage() { }

    private ChatMessage(long conversationId, ChatRole role, string content, AiUsage? usage = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Message content cannot be empty.");

        ConversationId = conversationId;
        Role = role;
        Content = content.Trim();
        Usage = usage;
        CreatedAt = DateTime.UtcNow;
    }

    internal static ChatMessage CreateUserMessage(long conversationId, string content) =>
        new(conversationId, ChatRole.User, content);

    internal static ChatMessage CreateAssistantMessage(
        long conversationId,
        string content,
        AiUsage? usage = null
    ) => new(conversationId, ChatRole.Assistant, content, usage);
}
