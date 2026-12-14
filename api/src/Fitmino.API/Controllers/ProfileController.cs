using Fitmino.API.Infrastructure;
using Fitmino.Application.DTOs;
using Fitmino.Application.UseCases.Users.Commands;
using Fitmino.Application.UseCases.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Fitmino.API.Controllers;

[ApiController]
[Route("api/profile")]
public sealed class ProfileController(ISender _sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ProfileDTO>> Get(CancellationToken ct)
    {
        return (await _sender.Send(new GetProfileQuery(), ct)).ToActionResult(this);
    }

    [HttpPut]
    public async Task<ActionResult<ProfileDTO>> Update(
        [FromBody] UpdateProfileRequest request,
        CancellationToken ct
    )
    {
        return (await _sender.Send(new UpdateProfileCommand(request), ct)).ToActionResult(this);
    }

    [HttpGet("calculations")]
    public async Task<ActionResult<ProfileCalculationsDTO>> Calculations(CancellationToken ct)
    {
        return (await _sender.Send(new GetProfileCalculationsQuery(), ct)).ToActionResult(this);
    }
}
