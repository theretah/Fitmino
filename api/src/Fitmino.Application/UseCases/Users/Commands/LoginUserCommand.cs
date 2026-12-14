using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.DTOs;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Users.Commands;

public record LoginUserCommand(LoginDTO LoginDTO) : ICommand<AuthResult>;

internal class LoginUserCommandHandler(IUnitOfWork _unit)
    : ICommandHandler<LoginUserCommand, AuthResult>
{
    public async Task<Result<AuthResult>> Handle(
        LoginUserCommand request,
        CancellationToken cancellationToken
    )
    {
        var authRes = await _unit.User.LoginAsync(request.LoginDTO, cancellationToken);
        return authRes != null ? authRes : new Error("Could not authenticate user");
    }
}
