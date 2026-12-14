using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Messaging;
using Fitmino.Application.Services;

namespace Fitmino.Application.UseCases.Users.Queries;

public sealed record GetProfileCalculationsQuery : IQuery<ProfileCalculationsDTO>;

public sealed class GetProfileCalculationsQueryHandler(ICurrentUser _currentUser, IUnitOfWork _unit)
    : IQueryHandler<GetProfileCalculationsQuery, ProfileCalculationsDTO>
{
    public async Task<Result<ProfileCalculationsDTO>> Handle(
        GetProfileCalculationsQuery request,
        CancellationToken ct
    )
    {
        var user = await _unit.User.GetByIdAsync(_currentUser.Id, ct);
        if (user == null)
            return new Error("User not found");

        var latest = (await _unit.DailyLog.GetRecentAsync(_currentUser.Id, 1, ct)).FirstOrDefault();
        return ProfileCalculator.Compute(user, latest);
    }
}
