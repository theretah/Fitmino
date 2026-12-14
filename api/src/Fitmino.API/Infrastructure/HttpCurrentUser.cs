using System.Security.Claims;
using Fitmino.Application.Abstractions.Security;

namespace Fitmino.API.Infrastructure;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid Id
    {
        get
        {
            var value = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(value, out _))
                throw new UnauthorizedAccessException(
                    "The authenticated principal has no valid user identifier."
                );

            return Guid.Parse(value);
        }
    }
}
