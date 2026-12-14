using Fitmino.Application.Abstractions.AI;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;
using Fitmino.Domain.Entities;
using Fitmino.Domain.Enums;

namespace Fitmino.Application.UseCases.Coach.Commands;

public sealed record ChatWithCoachCommand(ChatRequest Data) : ICommand<ChatResponse>;

public sealed class ChatWithCoachCommandHandler(
    ICurrentUser _currentUser,
    IUnitOfWork _unit,
    IAiCoachService _coachService
) : ICommandHandler<ChatWithCoachCommand, ChatResponse>
{
    private const int MaxHistoryMessages = 20;
    private const int MaxTextLength = 2000;

    public async Task<Result<ChatResponse>> Handle(
        ChatWithCoachCommand command,
        CancellationToken ct
    )
    {
        var text = command.Data.Message?.Trim();
        if (string.IsNullOrEmpty(text))
            return new Error("Message cannot be empty.");
        if (text.Length > MaxTextLength)
            return new Error($"Message is too long (max {MaxTextLength} characters).");

        var userId = _currentUser.Id;
        var user = await _unit.User.GetByIdAsync(userId, ct);
        if (user is null)
            return new Error("User not found");

        // Registration creates the conversation; accounts that predate that get it on first message.
        var conversation = await _unit.Conversation.GetByUserAsync(userId, ct);
        var isNew = conversation is null;
        conversation ??= Conversation.Start(userId, user.Name);

        IReadOnlyList<ChatMessage> previous = isNew
            ? []
            : await _unit.Conversation.GetMessagesAsync(
                conversation.Id,
                MaxHistoryMessages,
                ct: ct
            );

        var turns = previous.Select(m => new ChatTurnDTO(m.Role, m.Content)).ToList();

        // Providers need the conversation to start with a user turn; the greeting (or a window
        // that cuts mid-pair) would otherwise start with the coach.
        while (turns.Count > 0 && turns[0].Role != ChatRole.User)
            turns.RemoveAt(0);

        turns.Add(new ChatTurnDTO(ChatRole.User, text));

        var recent = await _unit.DailyLog.GetRecentAsync(userId, 14, ct);

        // AiCoachException is deliberately not caught here: nothing has been saved yet, so a failed
        // call leaves no half-written exchange and the client can simply retry.
        var reply = await _coachService.ChatAsync(turns, new CoachContext(user, recent), ct);
        if (string.IsNullOrWhiteSpace(reply.Text))
            return new Error("The AI coach returned an empty response.");

        var userMessage = conversation.AddUserMessage(text);
        var assistantMessage = conversation.AddAssistantMessage(reply.Text, reply.Usage);

        if (isNew)
            await _unit.Conversation.AddAsync(conversation, ct);

        await _unit.SaveChangesAsync(ct);

        return new ChatResponse(userMessage.ToDto(), assistantMessage.ToDto());
    }
}
