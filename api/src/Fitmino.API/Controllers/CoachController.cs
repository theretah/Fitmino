using Fitmino.API.Infrastructure;
using Fitmino.Application.DTOs;
using Fitmino.Application.UseCases.Coach.Commands;
using Fitmino.Application.UseCases.Coach.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Fitmino.API.Controllers;

[Route("api/coach")]
[ApiController]
public sealed class CoachController(ISender _sender) : ControllerBase
{
    [HttpGet("messages")]
    public async Task<ActionResult<IReadOnlyList<ChatMessageDTO>>> GetMessages(
        [FromQuery] int? limit = null,
        [FromQuery] long? beforeId = null,
        CancellationToken ct = default
    )
    {
        return (await _sender.Send(new GetMessagesQuery(limit ?? 50, beforeId), ct)).ToActionResult(
            this
        );
    }

    [HttpPost("chat")]
    [EnableRateLimiting("ai")]
    public async Task<ActionResult<ChatResponse>> Chat(
        [FromBody] ChatRequest request,
        CancellationToken ct
    )
    {
        return (await _sender.Send(new ChatWithCoachCommand(request), ct)).ToActionResult(this);
    }
}
