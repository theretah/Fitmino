using Fitmino.Application.Abstractions.Data;

namespace Fitmino.Persistence.Repositories;

internal class UnitOfWork(
    AppDbContext _db,
    IUserRepository _user,
    IDailyLogRepository _dailyLog,
    IWorkoutPlanRepository _workoutPlan,
    IConversationRepository _conversation
) : IUnitOfWork
{
    public IDailyLogRepository DailyLog { get; } = _dailyLog;

    public IUserRepository User { get; } = _user;

    public IWorkoutPlanRepository WorkoutPlan { get; } = _workoutPlan;

    public IConversationRepository Conversation { get; } = _conversation;

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await _db.SaveChangesAsync(ct);
    }
}
