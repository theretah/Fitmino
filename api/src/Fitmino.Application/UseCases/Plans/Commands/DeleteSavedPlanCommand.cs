using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Plans.Commands;

public sealed record DeleteSavedPlanCommand(Guid Id) : ICommand;

public sealed class DeleteSavedPlanCommandHandler(ICurrentUser _currentUser, IUnitOfWork _unit)
    : ICommandHandler<DeleteSavedPlanCommand>
{
    public async Task<Result> Handle(
        DeleteSavedPlanCommand request,
        CancellationToken cancellationToken
    )
    {
        var plan = await _unit.WorkoutPlan.GetByIdAsync(
            _currentUser.Id,
            request.Id,
            cancellationToken
        );
        if (plan == null)
            return new Error($"Workout plan {request.Id} was not found.");

        _unit.WorkoutPlan.Remove(plan);
        await _unit.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
