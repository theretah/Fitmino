using Fitmino.Domain.Entities;

namespace Fitmino.Application.Abstractions.Data;

public interface IConversationRepository
{
    Task<Conversation?> GetByUserAsync(Guid userId, CancellationToken ct = default);

    Task<IReadOnlyList<ChatMessage>> GetMessagesAsync(
        long conversationId,
        int count,
        long? beforeId = null,
        CancellationToken ct = default
    );

    Task AddAsync(Conversation conversation, CancellationToken ct = default);
}
