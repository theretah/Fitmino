using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.DTOs;
using Fitmino.Application.Messaging;
using Fitmino.Domain.Entities;

namespace Fitmino.Application.UseCases.Users.Commands;

public record RegisterUserCommand(RegisterDTO RegisterDTO) : ICommand<User>;

internal class RegisterUserCommandHandler(IUnitOfWork _unit)
    : ICommandHandler<RegisterUserCommand, User>
{
    public async Task<Result<User>> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken
    )
    {
        var user = await _unit.User.RegisterAsync(request.RegisterDTO, cancellationToken);
        return user != null ? user : new Error("Could not register user");
    }
}
