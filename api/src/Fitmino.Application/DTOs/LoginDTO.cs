using System.ComponentModel.DataAnnotations;

namespace Fitmino.Application.DTOs;

public sealed record LoginDTO(
    [Required, RegularExpression("^[a-zA-Z0-9]{3,32}$")] string Username,
    [Required, MinLength(1), MaxLength(128)] string Password
);
