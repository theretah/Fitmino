using Fitmino.Application.Abstractions.Data;
using Fitmino.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fitmino.Persistence.Repositories;

public sealed class DailyLogRepository(AppDbContext _db) : IDailyLogRepository
{
    private IQueryable<DailyLog> NewestFirst(Guid userId) =>
        _db
            .DailyLog.Where(l => l.UserId == userId)
            .OrderByDescending(l => l.Date)
            .ThenByDescending(l => l.CreatedAtUtc);

    public async Task<IReadOnlyList<DailyLog>> GetAllAsync(
        Guid userId,
        CancellationToken ct = default
    ) => await NewestFirst(userId).AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<DailyLog>> GetRecentAsync(
        Guid userId,
        int count,
        CancellationToken ct = default
    ) => await NewestFirst(userId).AsNoTracking().Take(count).ToListAsync(ct);

    public Task<DailyLog?> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default) =>
        _db.DailyLog.FirstOrDefaultAsync(l => l.UserId == userId && l.Id == id, ct);

    public Task<bool> ExistsOnDateAsync(
        Guid userId,
        DateOnly date,
        Guid? exceptId = null,
        CancellationToken ct = default
    ) =>
        _db.DailyLog.AnyAsync(
            l => l.UserId == userId && l.Date == date && (exceptId == null || l.Id != exceptId),
            ct
        );

    public async Task<HashSet<DateOnly>> GetDatesAsync(
        Guid userId,
        CancellationToken ct = default
    ) =>
        (
            await _db
                .DailyLog.Where(l => l.UserId == userId)
                .Select(l => l.Date)
                .Distinct()
                .ToListAsync(ct)
        ).ToHashSet();

    public async Task AddAsync(DailyLog log, CancellationToken ct = default) =>
        await _db.DailyLog.AddAsync(log, ct);

    public async Task AddRangeAsync(IEnumerable<DailyLog> logs, CancellationToken ct = default) =>
        await _db.DailyLog.AddRangeAsync(logs, ct);

    public void Remove(DailyLog log) => _db.DailyLog.Remove(log);
}
