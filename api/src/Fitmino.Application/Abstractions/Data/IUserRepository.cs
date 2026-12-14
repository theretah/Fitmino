using Fitmino.Application.DTOs;
using Fitmino.Domain.Entities;

namespace Fitmino.Application.Abstractions.Data;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<User?> RegisterAsync(RegisterDTO dto, CancellationToken ct = default);
    Task<AuthResult?> LoginAsync(LoginDTO dto, CancellationToken ct = default);
    Task<AuthResult?> RefreshAsync(string refreshToken, CancellationToken ct = default);
    Task RevokeAsync(string refreshToken, CancellationToken ct = default);
}
