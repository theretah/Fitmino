using Fitmino.Application.Abstractions.Data;
using Fitmino.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fitmino.Persistence.Repositories;

public sealed class WorkoutPlanRepository(AppDbContext _db) : IWorkoutPlanRepository
{
    public async Task<IReadOnlyList<WorkoutPlan>> GetAllAsync(
        Guid userId,
        CancellationToken ct = default
    ) =>
        await _db
            .WorkoutPlan.AsNoTracking()
            .Include(p => p.Exercises)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync(ct);

    public Task<WorkoutPlan?> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default) =>
        _db
            .WorkoutPlan.Include(p => p.Exercises)
            .FirstOrDefaultAsync(p => p.UserId == userId && p.Id == id, ct);

    public async Task AddAsync(WorkoutPlan plan, CancellationToken ct = default) =>
        await _db.WorkoutPlan.AddAsync(plan, ct);

    public void Remove(WorkoutPlan plan) => _db.WorkoutPlan.Remove(plan);
}
