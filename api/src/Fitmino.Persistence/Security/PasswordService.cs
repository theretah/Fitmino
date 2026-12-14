using Microsoft.AspNetCore.Identity;

namespace Fitmino.Persistence.Security;

public sealed class PasswordService
{
    private readonly PasswordHasher<object> _passwordHasher = new();

    public string Hash(string password) => _passwordHasher.HashPassword(null!, password);

    public PasswordVerificationResult Verify(string hashedPassword, string providedPassword) =>
        _passwordHasher.VerifyHashedPassword(null!, hashedPassword, providedPassword);
}
