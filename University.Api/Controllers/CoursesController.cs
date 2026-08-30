using MediatR;
using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.Application.Features.Courses.Commands.CreateCourse;
using University.Application.Features.Courses.Commands.DeleteCourse;
using University.Application.Features.Courses.Commands.UpdateCourse;
using University.Application.Features.Courses.Queries.GetAllCourses;
using University.Application.Features.Courses.Queries.GetCourseById;
using University.Application.Features.Courses.Queries.GetCoursePrerequisites;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly IMediator _mediator;
    public CoursesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] int? departmentId = null, [FromQuery] int? semesterId = null, [FromQuery] bool? isFull = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAllCoursesQuery(pageIndex, pageSize,
                departmentId, semesterId, isFull),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetCourseByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("{id:int}/prerequisites")]
    public async Task<IActionResult> GetPrerequisites(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetCoursePrerequisitesQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCourseCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById),
                new { id = result.Value!.Id },
                ApiResponse<object>.Ok(result.Value,
                    "Course created successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest(ApiResponse<object>.Fail(
                "ID in URL does not match ID in request body."));

        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Course updated successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteCourseCommand(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Course deleted successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }
}
