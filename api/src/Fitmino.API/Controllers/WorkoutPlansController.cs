using Fitmino.API.Infrastructure;
using Fitmino.Application.DTOs;
using Fitmino.Application.UseCases.Plans.Commands;
using Fitmino.Application.UseCases.Plans.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Fitmino.API.Controllers;

[ApiController]
[Route("api/workout-plans")]
public sealed class WorkoutPlansController(ISender _sender) : ControllerBase
{
    [HttpPost("generate")]
    [EnableRateLimiting("ai")]
    public async Task<ActionResult<GeneratedWorkoutPlanDTO>> Generate(
        [FromBody] GeneratePlanRequest request,
        CancellationToken ct
    )
    {
        var plan = await _sender.Send(new GenerateWorkoutPlanCommand(request), ct);
        return plan.ToActionResult(this);
    }

    [HttpPost]
    public async Task<ActionResult<SavedWorkoutPlanDTO>> Save(
        [FromBody] GeneratedWorkoutPlanDTO request,
        CancellationToken ct
    )
    {
        return (await _sender.Send(new SaveWorkoutPlanCommand(request), ct)).ToActionResult(this);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SavedWorkoutPlanDTO>>> GetAll(CancellationToken ct)
    {
        return (await _sender.Send(new GetSavedPlansQuery(), ct)).ToActionResult(this);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SavedWorkoutPlanDTO>> GetById(Guid id, CancellationToken ct)
    {
        return (await _sender.Send(new GetSavedPlanQuery(id), ct)).ToActionResult(this);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        return (await _sender.Send(new DeleteSavedPlanCommand(id), ct)).ToActionResult(this);
    }
}
