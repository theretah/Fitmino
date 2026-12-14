using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Users.Commands;

public record LogoutUserCommand(string RefreshToken) : ICommand;

internal class LogoutUserCommandHandler(IUnitOfWork _unit) : ICommandHandler<LogoutUserCommand>
{
    public async Task<Result> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        await _unit.User.RevokeAsync(refreshToken: request.RefreshToken, ct: cancellationToken);
        return Result.Success();
    }
}
