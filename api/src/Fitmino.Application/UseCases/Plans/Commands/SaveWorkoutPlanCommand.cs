using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Plans.Commands;

public sealed record SaveWorkoutPlanCommand(GeneratedWorkoutPlanDTO Plan)
    : ICommand<SavedWorkoutPlanDTO>;

public sealed class SaveWorkoutPlanCommandHandler(
    ICurrentUser _currentUser,
    IUnitOfWork _unit,
    TimeProvider clock
) : ICommandHandler<SaveWorkoutPlanCommand, SavedWorkoutPlanDTO>
{
    public async Task<Result<SavedWorkoutPlanDTO>> Handle(
        SaveWorkoutPlanCommand command,
        CancellationToken ct
    )
    {
        var plan = command.Plan.ToEntity(_currentUser.Id, clock.GetUtcNow());

        await _unit.WorkoutPlan.AddAsync(plan, ct);
        await _unit.SaveChangesAsync(ct);
        return plan.ToDto();
    }
}
