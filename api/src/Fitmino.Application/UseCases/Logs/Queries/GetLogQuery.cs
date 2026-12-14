using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Logs.Queries;

public sealed record GetLogQuery(Guid Id) : IQuery<LogDTO>;

public sealed class GetLogQueryHandler(ICurrentUser currentUser, IUnitOfWork unit)
    : IQueryHandler<GetLogQuery, LogDTO>
{
    public async Task<Result<LogDTO>> Handle(GetLogQuery request, CancellationToken ct)
    {
        var log = await unit.DailyLog.GetByIdAsync(currentUser.Id, request.Id, ct);
        return log is null ? new Error("Daily log was not found.") : log.ToDto();
    }
}
