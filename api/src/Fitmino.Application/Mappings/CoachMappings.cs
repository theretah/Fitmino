using Fitmino.Application.DTOs;
using Fitmino.Domain.Entities;

namespace Fitmino.Application.Mappings;

public static class CoachMappings
{
    public static ChatMessageDTO ToDto(this ChatMessage m) =>
        // SQL Server returns DateTime with Kind=Unspecified; mark it UTC so JSON gets a "Z" suffix.
        new(m.Id, m.Role, m.Content, DateTime.SpecifyKind(m.CreatedAt, DateTimeKind.Utc));
}
