using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Coach.Queries;

public sealed record GetMessagesQuery(int Limit = 50, long? BeforeId = null)
    : IQuery<IReadOnlyList<ChatMessageDTO>>;

public sealed class GetMessagesQueryHandler(ICurrentUser currentUser, IUnitOfWork unit)
    : IQueryHandler<GetMessagesQuery, IReadOnlyList<ChatMessageDTO>>
{
    private const int MaxLimit = 200;

    public async Task<Result<IReadOnlyList<ChatMessageDTO>>> Handle(
        GetMessagesQuery request,
        CancellationToken ct
    )
    {
        var conversation = await unit.Conversation.GetByUserAsync(currentUser.Id, ct);
        if (conversation is null)
            return new List<ChatMessageDTO>(); // account created before conversations existed

        var limit = Math.Clamp(request.Limit, 1, MaxLimit);
        var messages = await unit.Conversation.GetMessagesAsync(
            conversation.Id,
            limit,
            request.BeforeId,
            ct
        );
        return messages.Select(m => m.ToDto()).ToList();
    }
}
