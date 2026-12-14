using Fitmino.Application.Abstractions.Data;
using Fitmino.Application.DTOs;
using Fitmino.Application.Messaging;

namespace Fitmino.Application.UseCases.Users.Commands;

public record RefreshUserTokenCommand(string RefreshToken) : ICommand<AuthResult>;

internal class RefreshUserTokenCommandHandler(IUnitOfWork _unit)
    : ICommandHandler<RefreshUserTokenCommand, AuthResult>
{
    public async Task<Result<AuthResult>> Handle(
        RefreshUserTokenCommand request,
        CancellationToken cancellationToken
    )
    {
        var authResult = await _unit.User.RefreshAsync(request.RefreshToken, cancellationToken);

        return authResult;
    }
}
