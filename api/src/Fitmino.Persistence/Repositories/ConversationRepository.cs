using Fitmino.Application.Abstractions.Data;
using Fitmino.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fitmino.Persistence.Repositories;

public sealed class ConversationRepository(AppDbContext _db) : IConversationRepository
{
    public Task<Conversation?> GetByUserAsync(Guid userId, CancellationToken ct = default) =>
        _db.Conversation.FirstOrDefaultAsync(c => c.UserId == userId, ct);

    public async Task<IReadOnlyList<ChatMessage>> GetMessagesAsync(
        long conversationId,
        int count,
        long? beforeId = null,
        CancellationToken ct = default
    )
    {
        var query = _db.ChatMessage.AsNoTracking().Where(m => m.ConversationId == conversationId);
        if (beforeId is { } before)
            query = query.Where(m => m.Id < before);

        // Ids are identity values, so they order messages exactly as they were written.
        var messages = await query.OrderByDescending(m => m.Id).Take(count).ToListAsync(ct);
        messages.Reverse();
        return messages;
    }

    public async Task AddAsync(Conversation conversation, CancellationToken ct = default) =>
        await _db.Conversation.AddAsync(conversation, ct);
}
