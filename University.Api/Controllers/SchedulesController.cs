using MediatR;
using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.Application.Features.Schedules.Commands.CreateSchedule;
using University.Application.Features.Schedules.Commands.DeleteSchedule;
using University.Application.Features.Schedules.Commands.UpdateSchedule;
using University.Application.Features.Schedules.Queries.GetAllSchedules;
using University.Application.Features.Schedules.Queries.GetScheduleById;
using University.Application.Features.Schedules.Queries.GetWeeklySchedule;

[ApiController]
[Route("api/[controller]")]
public class SchedulesController : ControllerBase
{
    private readonly IMediator _mediator;
    public SchedulesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] int? semesterId = null, [FromQuery] int? departmentId = null, [FromQuery] int? professorId = null, [FromQuery] int? classroomId = null, [FromQuery] DayOfWeek? day = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAllSchedulesQuery(pageIndex, pageSize,
                semesterId, departmentId, professorId, classroomId, day),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetScheduleByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("weekly")]
    public async Task<IActionResult> GetWeekly([FromQuery] int semesterId, [FromQuery] int? departmentId = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetWeeklyScheduleQuery(semesterId, departmentId),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateScheduleCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById),
                new { id = result.Value!.Id },
                ApiResponse<object>.Ok(result.Value,
                    "Schedule created successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateScheduleCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest(ApiResponse<object>.Fail(
                "ID in URL does not match ID in request body."));

        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Schedule updated successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteScheduleCommand(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Schedule deleted successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }
}