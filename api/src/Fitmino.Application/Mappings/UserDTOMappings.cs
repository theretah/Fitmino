using Fitmino.Application.DTOs;
using Fitmino.Domain.Entities;

namespace Fitmino.Application.Mappings;

public static class UserDTOMappings
{
    public static UserResponseDTO ToResponse(this User user) =>
        new(
            Id: user.Id,
            Username: user.Username,
            Name: user.Name,
            Age: user.Age,
            Gender: user.Gender,
            Height: user.Height.Centimeters,
            Weight: user.Weight.Kilograms,
            TargetWeight: user.TargetWeight.Kilograms,
            Level: user.Level,
            Equipment: user.Equipment,
            WeeklyDays: user.WeeklyDays
        );

    public static ProfileDTO ToProfile(this User user) =>
        new(
            Name: user.Name,
            Age: user.Age,
            Gender: user.Gender,
            Height: user.Height.Centimeters,
            TargetWeight: user.TargetWeight.Kilograms,
            Level: user.Level,
            Equipment: user.Equipment,
            WeeklyDays: user.WeeklyDays,
            Weight: user.Weight.Kilograms
        );
}
