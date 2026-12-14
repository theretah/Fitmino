namespace Fitmino.Domain.Entities;

public class RefreshToken
{
    public long Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public Guid FamilyId { get; set; }
    public string TokenHash { get; set; } = default!;

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }

    public RefreshToken() { }
}
