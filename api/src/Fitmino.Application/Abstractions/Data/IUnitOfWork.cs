namespace Fitmino.Application.Abstractions.Data;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);

    IDailyLogRepository DailyLog { get; }
    IUserRepository User { get; }
    IWorkoutPlanRepository WorkoutPlan { get; }
    IConversationRepository Conversation { get; }
}
