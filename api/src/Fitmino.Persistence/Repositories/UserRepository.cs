using System.Security.Cryptography;
using System.Text;
using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Options;
using Fitmino.Domain.Entities;
using Fitmino.Domain.ValueObjects;
using Fitmino.Persistence.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Fitmino.Persistence.Repositories;

public sealed class UserRepository(
    AppDbContext _db,
    PasswordService _passwordService,
    IOptions<JwtOptions> _jwtOptions,
    ITokenService _jwtService,
    TimeProvider _time
) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.User.AsNoTracking().FirstOrDefaultAsync(user => user.Id == id, ct)
        ?? Task.FromResult<User?>(null);

    public async Task<AuthResult?> LoginAsync(LoginDTO dto, CancellationToken ct = default)
    {
        var username = dto.Username.Trim().ToLowerInvariant();

        var user = await _db.User.FirstOrDefaultAsync(u => u.Username == username, ct);
        if (user is null)
        {
            return null;
        }

        var verify = _passwordService.Verify(user.PasswordHash, dto.Password);
        if (verify == PasswordVerificationResult.Failed)
            return null;

        if (verify == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = _passwordService.Hash(dto.Password);

        var (rawRefresh, refreshEntity) = CreateRefreshToken(user.Id, Guid.NewGuid());
        _db.RefreshToken.Add(refreshEntity);
        await _db.SaveChangesAsync(ct);

        return BuildResult(user, rawRefresh, refreshEntity.ExpiresAt);
    }

    public async Task<AuthResult?> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var now = _time.GetUtcNow();
        var hash = HashToken(refreshToken);

        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        var stored = await _db
            .RefreshToken.Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

        if (stored is null)
        {
            await transaction.RollbackAsync(ct);
            return null;
        }

        // Reuse of a previously consumed/revoked token is treated as token theft:
        // revoke every token in its family.
        if (stored.UsedAt is not null || stored.RevokedAt is not null)
        {
            await RevokeFamilyAsync(stored.FamilyId, now, ct);
            await transaction.CommitAsync(ct);
            return null;
        }

        if (stored.ExpiresAt <= now)
        {
            await transaction.RollbackAsync(ct);
            return null;
        }

        var claimed = await _db
            .RefreshToken.Where(t => t.Id == stored.Id && t.UsedAt == null && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.UsedAt, now), ct);

        if (claimed == 0)
        {
            await RevokeFamilyAsync(stored.FamilyId, now, ct);
            await transaction.CommitAsync(ct);
            return null;
        }

        var (rawNew, newEntity) = CreateRefreshToken(stored.UserId, stored.FamilyId);
        _db.RefreshToken.Add(newEntity);
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return BuildResult(stored.User, rawNew, newEntity.ExpiresAt);
    }

    public async Task<User?> RegisterAsync(RegisterDTO dto, CancellationToken ct = default)
    {
        var username = dto.Username.Trim().ToLowerInvariant();

        if (await _db.User.AnyAsync(u => u.Username == username, ct))
            return null;

        var user = new User
        {
            Username = username,
            Name = dto.Name.Trim(),
            Age = dto.Age,
            Gender = dto.Gender,
            Height = Height.FromCentimeters(dto.Height),
            Weight = Weight.FromKilograms(dto.Weight),
            TargetWeight = Weight.FromKilograms(dto.TargetWeight),
            Level = dto.TrainingLevel,
            Equipment = dto.Equipment,
            WeeklyDays = dto.WeeklyDays,
            PasswordHash = _passwordService.Hash(dto.Password),
        };

        await _db.User.AddAsync(user, ct);

        // The user's one conversation with the coach is created together with the account
        // (same SaveChanges, so either both exist or neither does).
        await _db.Conversation.AddAsync(Conversation.Start(user.Id, user.Name), ct);
        try
        {
            await _db.SaveChangesAsync(ct);
            return user;
        }
        catch (DbUpdateException)
        {
            // Handles the race where two registrations pass the pre-check concurrently.
            if (await _db.User.AnyAsync(u => u.Username == username, ct))
                return null;
            throw;
        }
    }

    // Logout
    public async Task RevokeAsync(string refreshToken, CancellationToken ct = default)
    {
        var hash = HashToken(refreshToken);

        var familyId = await _db
            .RefreshToken.Where(t => t.TokenHash == hash)
            .Select(t => (Guid?)t.FamilyId)
            .FirstOrDefaultAsync(ct);

        if (familyId is not null)
            await RevokeFamilyAsync(familyId.Value, _time.GetUtcNow(), ct);
    }

    private async Task<int> RevokeFamilyAsync(
        Guid familyId,
        DateTimeOffset now,
        CancellationToken ct = default
    ) =>
        await _db
            .RefreshToken.Where(t => t.FamilyId == familyId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);

    private static string HashToken(string raw) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));

    private (string Raw, RefreshToken Entity) CreateRefreshToken(Guid userId, Guid familyId)
    {
        var raw = Convert.ToHexString(RandomNumberGenerator.GetBytes(64));
        var now = _time.GetUtcNow();

        var entity = new RefreshToken
        {
            UserId = userId,
            FamilyId = familyId,
            TokenHash = HashToken(raw),
            CreatedAt = now,
            ExpiresAt = now.AddDays(_jwtOptions.Value.RefreshTokenDays),
        };
        return (raw, entity);
    }

    private AuthResult BuildResult(User user, string rawRefresh, DateTimeOffset refreshExpires)
    {
        var accessLifetime = TimeSpan.FromMinutes(_jwtOptions.Value.AccessTokenMinutes);
        var accessToken = _jwtService.GenerateAccessToken(user);

        return new AuthResult(
            accessToken,
            (int)accessLifetime.TotalSeconds,
            rawRefresh,
            refreshExpires,
            user
        );
    }
}
