using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Application.UseCases.Logs.Commands;

public sealed record UpdateLogCommand(Guid Id, SaveLogRequest Data) : ICommand<LogDTO>;

public sealed class UpdateLogCommandHandler(ICurrentUser _currentUser, IUnitOfWork _unit)
    : ICommandHandler<UpdateLogCommand, LogDTO>
{
    public async Task<Result<LogDTO>> Handle(UpdateLogCommand request, CancellationToken ct)
    {
        var d = request.Data;

        var log = await _unit.DailyLog.GetByIdAsync(_currentUser.Id, request.Id, ct);
        if (log == null)
            return new Error($"Daily log not found. {request.Id}");

        if (await _unit.DailyLog.ExistsOnDateAsync(_currentUser.Id, d.Date, request.Id, ct))
            return new Error("A log for this date already exists.");

        log.Date = d.Date;
        log.Weight = Weight.FromKilograms(d.Weight);
        log.BodyFat = d.BodyFat;
        log.SleepHours = d.Sleep;
        log.Energy = d.Energy;
        log.Soreness = d.Soreness;
        log.Calories = d.Calories;
        log.ProteinGrams = d.Protein;
        log.Notes = d.Notes;

        await _unit.SaveChangesAsync(ct);

        return log.ToDto();
    }
}
