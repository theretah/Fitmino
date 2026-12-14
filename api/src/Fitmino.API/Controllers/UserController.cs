using System.Security.Claims;
using Fitmino.Application.Abstractions;
using Fitmino.Application.DTOs;
using Fitmino.Application.Mappings;
using Fitmino.Application.UseCases.Users.Commands;
using Fitmino.Application.UseCases.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Fitmino.API.Controllers;

[ApiController]
[Route("api/user")]
public sealed class UserController(TimeProvider _timeProvider, ISender _sender) : ControllerBase
{
    private const string AccessCookieName = "access_token";
    private const string RefreshCookieName = "refresh";

    [AllowAnonymous]
    [HttpGet("csrf")]
    public IActionResult GetCsrfToken([FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { token = tokens.RequestToken });
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginDTO loginDTO,
        CancellationToken ct
    )
    {
        var result = await _sender.Send(new LoginUserCommand(loginDTO), ct);
        if (!result.IsSuccess || result.Value == null)
            return Unauthorized(new { message = "نام کاربری یا پسورد نامعتبر است." });

        var authRes = result.Value;

        SetAccessCookie(authRes.AccessToken, authRes.AccessExpiresIn);
        SetRefreshCookie(authRes.RefreshToken, authRes.RefreshExpiresAt);
        return Ok(new LoginResponse(authRes.AccessExpiresIn, authRes.User.ToResponse()));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserResponseDTO>> GetUser(CancellationToken ct)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(idClaim, out var userId))
            return Unauthorized();

        var result = await _sender.Send(new GetUserQuery(userId), ct);
        return result.Value is null ? NotFound() : Ok(result.Value.ToResponse());
    }

    [AllowAnonymous]
    [HttpDelete("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        if (
            Request.Cookies.TryGetValue(RefreshCookieName, out var token)
            && !string.IsNullOrWhiteSpace(token)
        )
            await _sender.Send(new LogoutUserCommand(token), ct);

        ClearAuthCookies();
        return Ok();
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResponse>> Refresh(CancellationToken ct)
    {
        if (
            !Request.Cookies.TryGetValue(RefreshCookieName, out var token)
            || string.IsNullOrWhiteSpace(token)
        )
        {
            ClearAuthCookies();
            return Unauthorized();
        }

        var result = await _sender.Send(new RefreshUserTokenCommand(token), ct);
        if (!result.IsSuccess || result.Value == null)
        {
            ClearAuthCookies();
            return Unauthorized();
        }

        var res = result.Value;

        SetAccessCookie(res.AccessToken, res.AccessExpiresIn);
        SetRefreshCookie(res.RefreshToken, res.RefreshExpiresAt);
        return Ok(new LoginResponse(res.AccessExpiresIn, res.User.ToResponse()));
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("register")]
    public async Task<ActionResult<UserResponseDTO>> Register(
        [FromBody] RegisterDTO registerDTO,
        CancellationToken ct
    )
    {
        var result = await _sender.Send(new RegisterUserCommand(registerDTO), ct);
        if (!result.IsSuccess)
            return Conflict(new { message = "Username already in use." });

        return StatusCode(StatusCodes.Status201Created, result.Value.ToResponse());
    }

    private void SetAccessCookie(string token, int expiresInSeconds)
    {
        Response.Cookies.Append(
            AccessCookieName,
            token,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/",
                Expires = _timeProvider.GetUtcNow().AddSeconds(expiresInSeconds),
                IsEssential = true,
            }
        );
    }

    private void SetRefreshCookie(string token, DateTimeOffset expiresAt)
    {
        Response.Cookies.Append(RefreshCookieName, token, RefreshCookieOptions(expiresAt));
    }

    private static CookieOptions RefreshCookieOptions(DateTimeOffset? expires)
    {
        return new()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/api/user",
            Expires = expires,
            IsEssential = true,
        };
    }

    private void ClearAuthCookies()
    {
        Response.Cookies.Delete(
            AccessCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/",
            }
        );
        Response.Cookies.Delete(RefreshCookieName, RefreshCookieOptions(null));
    }
}
