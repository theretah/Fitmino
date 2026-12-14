namespace Fitmino.Application.DTOs;

// The access and refresh tokens are transported only in HttpOnly cookies.
public sealed record LoginResponse(int ExpiresInSeconds, UserResponseDTO User);
