using MediatR;
using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.Application.Features.Professors.Commands.CreateProfessor;
using University.Application.Features.Professors.Commands.DeactivateProfessor;
using University.Application.Features.Professors.Commands.DeleteProfessor;
using University.Application.Features.Professors.Commands.UpdateProfessor;
using University.Application.Features.Professors.Queries.GetAllProfessors;
using University.Application.Features.Professors.Queries.GetProfessorById;
using University.Application.Features.Professors.Queries.GetProfessorSchedule;
using University.Core.Enums;

[ApiController]
[Route("api/[controller]")]
public class ProfessorsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProfessorsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] int? departmentId = null, [FromQuery] ProfessorRank? rank = null, [FromQuery] bool? isActive = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAllProfessorsQuery(pageIndex, pageSize,
                departmentId, rank, isActive),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetProfessorByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("{id:int}/schedule")]
    public async Task<IActionResult> GetSchedule(int id, [FromQuery] int? semesterId = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetProfessorScheduleQuery(id, semesterId),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProfessorCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById),
                new { id = result.Value!.Id },
                ApiResponse<object>.Ok(result.Value,
                    "Professor created successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProfessorCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest(ApiResponse<object>.Fail(
                "ID in URL does not match ID in request body."));

        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Professor updated successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteProfessorCommand(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Professor deleted successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeactivateProfessorCommand(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Professor deactivated successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }
}
