using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;
using Fitmino.Domain.Entities;

namespace Fitmino.Application.UseCases.Users.Queries;

public sealed record GetProfileQuery : IQuery<ProfileDTO>;

public sealed class GetProfileQueryHandler(ICurrentUser currentUser, IUnitOfWork unit)
    : IQueryHandler<GetProfileQuery, ProfileDTO>
{
    public async Task<Result<ProfileDTO>> Handle(GetProfileQuery request, CancellationToken ct)
    {
        var user = await unit.User.GetByIdAsync(currentUser.Id, ct);
        return user is null ? new Error("User not found") : user.ToProfile();
    }
}
