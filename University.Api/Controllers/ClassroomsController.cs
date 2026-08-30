using MediatR;
using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.Application.Features.Classrooms.Commands.CreateClassroom;
using University.Application.Features.Classrooms.Commands.DeleteClassroom;
using University.Application.Features.Classrooms.Commands.UpdateClassroom;
using University.Application.Features.Classrooms.Queries.GetAllClassrooms;
using University.Application.Features.Classrooms.Queries.GetAvailableClassrooms;
using University.Application.Features.Classrooms.Queries.GetClassroomById;

[ApiController]
[Route("api/[controller]")]
public class ClassroomsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ClassroomsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] string? building = null, [FromQuery] int? minCapacity = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAllClassroomsQuery(pageIndex, pageSize, building, minCapacity),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetClassroomByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable([FromQuery] DayOfWeek day, [FromQuery] TimeOnly startTime, [FromQuery] TimeOnly endTime, [FromQuery] int? minCapacity = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAvailableClassroomsQuery(day, startTime, endTime, minCapacity),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClassroomCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById),
                new { id = result.Value!.Id },
                ApiResponse<object>.Ok(result.Value,
                    "Classroom created successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateClassroomCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest(ApiResponse<object>.Fail(
                "ID in URL does not match ID in request body."));

        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Classroom updated successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteClassroomCommand(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Classroom deleted successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }
}
