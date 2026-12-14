using Fitmino.Domain.Entities;

namespace Fitmino.Application.Abstractions.Data;

public interface IWorkoutPlanRepository
{
    Task<IReadOnlyList<WorkoutPlan>> GetAllAsync(Guid userId, CancellationToken ct = default);
    Task<WorkoutPlan?> GetByIdAsync(Guid userId, Guid id, CancellationToken ct = default);
    Task AddAsync(WorkoutPlan plan, CancellationToken ct = default);
    void Remove(WorkoutPlan plan);
}
