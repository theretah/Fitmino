using Fitmino.Domain.Entities;

namespace Fitmino.Application.DTOs;

public record AuthResult(
    string AccessToken,
    int AccessExpiresIn,
    string RefreshToken,
    DateTimeOffset RefreshExpiresAt,
    User User
);
