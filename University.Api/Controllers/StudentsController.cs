using MediatR;
using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.Application.Features.Students.Commands.ChangeStudentStatus;
using University.Application.Features.Students.Commands.CreateStudent;
using University.Application.Features.Students.Commands.DeleteStudent;
using University.Application.Features.Students.Commands.UpdateStudent;
using University.Application.Features.Students.Queries.GetAllStudents;
using University.Application.Features.Students.Queries.GetStudentById;
using University.Application.Features.Students.Queries.GetStudentTranscript;
using University.Core.Enums;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IMediator _mediator;
    public StudentsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] int? departmentId = null, [FromQuery] StudentLevel? level = null, [FromQuery] StudentStatus? status = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAllStudentsQuery(pageIndex, pageSize,
                departmentId, level, status),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetStudentByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("{id:int}/transcript")]
    public async Task<IActionResult> GetTranscript(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetStudentTranscriptQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById),
                new { id = result.Value!.Id },
                ApiResponse<object>.Ok(result.Value,
                    "Student created successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest(ApiResponse<object>.Fail(
                "ID in URL does not match ID in request body."));

        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Student updated successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeStudentStatusCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest(ApiResponse<object>.Fail(
                "ID in URL does not match ID in request body."));

        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Student status updated successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteStudentCommand(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Student deleted successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }
}
