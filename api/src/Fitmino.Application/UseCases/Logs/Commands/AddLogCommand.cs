using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;
using Fitmino.Domain.Entities;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Application.UseCases.Logs.Commands;

public sealed record AddLogCommand(SaveLogRequest Data) : ICommand<LogDTO>;

public sealed class AddLogCommandHandler(
    ICurrentUser _currentUser,
    IUnitOfWork _unit,
    TimeProvider clock
) : ICommandHandler<AddLogCommand, LogDTO>
{
    public async Task<Result<LogDTO>> Handle(AddLogCommand command, CancellationToken ct)
    {
        var d = command.Data;

        if (await _unit.DailyLog.ExistsOnDateAsync(_currentUser.Id, d.Date, null, ct))
            return new Error("A log for this date already exists.");

        var log = new DailyLog
        {
            UserId = _currentUser.Id,
            Date = d.Date,
            CreatedAtUtc = clock.GetUtcNow(),
            Weight = Weight.FromKilograms(d.Weight),
            BodyFat = d.BodyFat,
            SleepHours = d.Sleep,
            Energy = d.Energy,
            Soreness = d.Soreness,
            Calories = d.Calories,
            ProteinGrams = d.Protein,
            Notes = d.Notes,
        };

        await _unit.DailyLog.AddAsync(log, ct);
        await _unit.SaveChangesAsync(ct);
        return log.ToDto();
    }
}
