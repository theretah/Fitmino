using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Logs.Commands;

public sealed record DeleteLogCommand(Guid Id) : ICommand;

public sealed class DeleteLogCommandHandler(ICurrentUser _currentUser, IUnitOfWork _unit)
    : ICommandHandler<DeleteLogCommand>
{
    public async Task<Result> Handle(DeleteLogCommand request, CancellationToken ct)
    {
        var log = await _unit.DailyLog.GetByIdAsync(_currentUser.Id, request.Id, ct);
        if (log == null)
            return new Error($"Daily log not found. {request.Id}");

        _unit.DailyLog.Remove(log);
        await _unit.SaveChangesAsync(ct);

        return Result.Success();
    }
}
