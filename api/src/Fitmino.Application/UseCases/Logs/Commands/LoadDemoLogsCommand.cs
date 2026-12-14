using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Messaging;
using Fitmino.Application.Services;

namespace Fitmino.Application.UseCases.Logs.Commands;

public sealed record LoadDemoLogsCommand : ICommand<LoadDemoLogsResult>;

public sealed class LoadDemoLogsCommandHandler(
    ICurrentUser currentUser,
    IUnitOfWork unit,
    TimeProvider clock
) : ICommandHandler<LoadDemoLogsCommand, LoadDemoLogsResult>
{
    public async Task<Result<LoadDemoLogsResult>> Handle(
        LoadDemoLogsCommand request,
        CancellationToken ct
    )
    {
        var userId = currentUser.Id;
        var existing = await unit.DailyLog.GetDatesAsync(userId, ct);
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var demo = DemoLogFactory.Build(userId, today, existing);
        if (demo.Count == 0)
            return new LoadDemoLogsResult(0);

        await unit.DailyLog.AddRangeAsync(demo, ct);
        await unit.SaveChangesAsync(ct);
        return new LoadDemoLogsResult(demo.Count);
    }
}
