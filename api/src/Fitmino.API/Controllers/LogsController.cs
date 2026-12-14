using Fitmino.API.Infrastructure;
using Fitmino.Application.DTOs;
using Fitmino.Application.UseCases.Logs.Commands;
using Fitmino.Application.UseCases.Logs.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Fitmino.API.Controllers;

[ApiController]
[Route("api/logs")]
public sealed class LogsController(ISender _sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LogDTO>>> GetAll(CancellationToken ct)
    {
        return (await _sender.Send(new GetLogsQuery(), ct)).ToActionResult(this);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LogDTO>> GetById(Guid id, CancellationToken ct)
    {
        return (await _sender.Send(new GetLogQuery(id), ct)).ToActionResult(this);
    }

    [HttpPost]
    public async Task<ActionResult<LogDTO>> Add(
        [FromBody] SaveLogRequest request,
        CancellationToken ct
    )
    {
        return (await _sender.Send(new AddLogCommand(request), ct)).ToActionResult(this);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<LogDTO>> Update(
        Guid id,
        [FromBody] SaveLogRequest request,
        CancellationToken ct
    )
    {
        return (await _sender.Send(new UpdateLogCommand(id, request), ct)).ToActionResult(this);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        return (await _sender.Send(new DeleteLogCommand(id), ct)).ToActionResult(this);
    }

    [HttpPost("demo")]
    public async Task<ActionResult<LoadDemoLogsResult>> LoadDemo(CancellationToken ct)
    {
        return (await _sender.Send(new LoadDemoLogsCommand(), ct)).ToActionResult(this);
    }
}
