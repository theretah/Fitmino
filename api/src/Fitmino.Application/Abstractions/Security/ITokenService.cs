using Fitmino.Domain.Entities;

namespace Fitmino.Application.Abstractions.Security;

public interface ITokenService
{
    string GenerateAccessToken(User user);
}
