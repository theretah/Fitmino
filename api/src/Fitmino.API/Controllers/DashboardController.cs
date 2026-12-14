using Fitmino.API.Infrastructure;
using Fitmino.Application.DTOs;
using Fitmino.Application.UseCases.Dashboard.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Fitmino.API.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController(ISender _sender) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryDTO?>> Summary(CancellationToken ct)
    {
        return (await _sender.Send(new GetDashboardSummaryQuery(), ct)).ToActionResult(this);
    }
}
