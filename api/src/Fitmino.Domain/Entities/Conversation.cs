using Fitmino.Domain.ValueObjects;

namespace Fitmino.Domain.Entities;

public sealed class Conversation
{
    public long Id { get; private set; }

    public Guid UserId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    private readonly List<ChatMessage> _messages = [];

    public IReadOnlyCollection<ChatMessage> Messages => _messages.AsReadOnly();

    private Conversation() { }

    private Conversation(Guid userId)
    {
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public static Conversation Start(Guid userId, string userName)
    {
        var conversation = new Conversation(userId);
        //conversation.AddAssistantMessage(
        //    $"Hi {userName.Trim()}, how can I help you as your fitness coach?"
        //);
        return conversation;
    }

    public ChatMessage AddUserMessage(string content)
    {
        var message = ChatMessage.CreateUserMessage(Id, content);

        _messages.Add(message);
        UpdatedAt = DateTime.UtcNow;

        return message;
    }

    public ChatMessage AddAssistantMessage(string content, AiUsage? usage = null)
    {
        var message = ChatMessage.CreateAssistantMessage(Id, content, usage);

        _messages.Add(message);
        UpdatedAt = DateTime.UtcNow;

        return message;
    }
}
