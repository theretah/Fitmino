using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.Messaging;
using Fitmino.Domain.ValueObjects;

namespace Fitmino.Application.UseCases.Users.Commands;

public sealed record UpdateProfileCommand(UpdateProfileRequest Data) : ICommand<ProfileDTO>;

public sealed class UpdateProfileCommandHandler(ICurrentUser currentUser, IUnitOfWork unit)
    : ICommandHandler<UpdateProfileCommand, ProfileDTO>
{
    public async Task<Result<ProfileDTO>> Handle(UpdateProfileCommand command, CancellationToken ct)
    {
        var d = command.Data;
        var user = await unit.User.GetByIdAsync(currentUser.Id, ct);
        if (user is null)
            return new Error("User not found");

        user.Name = d.Name.Trim();
        user.Age = d.Age;
        user.Gender = d.Gender;
        user.Height = Height.FromCentimeters(d.Height);
        user.Weight = Weight.FromKilograms(d.Weight);
        user.TargetWeight = Weight.FromKilograms(d.TargetWeight);
        user.Level = d.Level;
        user.Equipment = d.Equipment;
        user.WeeklyDays = d.WeeklyDays;

        await unit.SaveChangesAsync(ct);
        return user.ToProfile();
    }
}
