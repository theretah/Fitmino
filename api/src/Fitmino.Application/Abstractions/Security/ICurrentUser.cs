namespace Fitmino.Application.Abstractions.Security;

public interface ICurrentUser
{
    Guid Id { get; }
}
