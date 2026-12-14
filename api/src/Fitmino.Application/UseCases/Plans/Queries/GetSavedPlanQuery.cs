using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Plans.Queries;

public sealed record GetSavedPlanQuery(Guid Id) : IQuery<SavedWorkoutPlanDTO>;

public sealed class GetSavedPlanQueryHandler(ICurrentUser currentUser, IWorkoutPlanRepository plans)
    : IQueryHandler<GetSavedPlanQuery, SavedWorkoutPlanDTO>
{
    public async Task<Result<SavedWorkoutPlanDTO>> Handle(
        GetSavedPlanQuery request,
        CancellationToken ct
    )
    {
        var plan = await plans.GetByIdAsync(currentUser.Id, request.Id, ct);
        return plan is null ? new Error($"Workout plan {request.Id} was not found.") : plan.ToDto();
    }
}
