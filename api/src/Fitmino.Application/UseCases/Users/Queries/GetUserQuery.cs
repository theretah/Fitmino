using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Messaging;
using Fitmino.Domain.Entities;

namespace Fitmino.Application.UseCases.Users.Queries;

public sealed record GetUserQuery(Guid Id) : IQuery<User>;

public sealed class GetUserQueryHandler(IUnitOfWork unit) : IQueryHandler<GetUserQuery, User>
{
    public async Task<Result<User>> Handle(GetUserQuery request, CancellationToken ct)
    {
        var user = await unit.User.GetByIdAsync(request.Id, ct);
        return user is null ? new Error("User not found") : user;
    }
}
