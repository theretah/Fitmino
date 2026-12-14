using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Plans.Queries;

public sealed record GetSavedPlansQuery : IQuery<IReadOnlyList<SavedWorkoutPlanDTO>>;

public sealed class GetSavedPlansQueryHandler(
    ICurrentUser currentUser,
    IWorkoutPlanRepository plans
) : IQueryHandler<GetSavedPlansQuery, IReadOnlyList<SavedWorkoutPlanDTO>>
{
    public async Task<Result<IReadOnlyList<SavedWorkoutPlanDTO>>> Handle(
        GetSavedPlansQuery request,
        CancellationToken ct
    )
    {
        var plansForUser = await plans.GetAllAsync(currentUser.Id, ct);
        return plansForUser.Select(plan => plan.ToDto()).ToList();
    }
}
