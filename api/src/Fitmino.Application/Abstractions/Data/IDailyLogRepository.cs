using Fitmino.Domain.Entities;

namespace Fitmino.Application.Abstractions.Data;

public interface IDailyLogRepository
{
    Task<IReadOnlyList<DailyLog>> GetAllAsync(Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<DailyLog>> GetRecentAsync(
        Guid userId,
        int count,
        CancellationToken ct = default
    );
    Task<DailyLog?> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default);
    Task<bool> ExistsOnDateAsync(
        Guid userId,
        DateOnly date,
        Guid? exceptId = null,
        CancellationToken ct = default
    );
    Task<HashSet<DateOnly>> GetDatesAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(DailyLog log, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<DailyLog> logs, CancellationToken ct = default);
    void Remove(DailyLog log);
}
