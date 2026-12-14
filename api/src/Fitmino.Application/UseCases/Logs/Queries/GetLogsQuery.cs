using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Logs.Queries;

public sealed record GetLogsQuery : IQuery<IReadOnlyList<LogDTO>>;

public sealed class GetLogsQueryHandler(ICurrentUser currentUser, IUnitOfWork unit)
    : IQueryHandler<GetLogsQuery, IReadOnlyList<LogDTO>>
{
    public async Task<Result<IReadOnlyList<LogDTO>>> Handle(
        GetLogsQuery request,
        CancellationToken ct
    )
    {
        var logs = await unit.DailyLog.GetAllAsync(currentUser.Id, ct);
        return logs.Select(log => log.ToDto()).ToList();
    }
}
