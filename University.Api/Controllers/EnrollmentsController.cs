using MediatR;
using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.Application.Features.Enrollment.Commands.DropEnrollment;
using University.Application.Features.Enrollment.Commands.EnrollStudent;
using University.Application.Features.Enrollment.Queries.GetCourseRoster;
using University.Application.Features.Enrollment.Queries.GetEnrollmentStats;
using University.Application.Features.Enrollment.Queries.GetStudentEnrollments;
using University.Core.Enums;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly IMediator _mediator;
    public EnrollmentsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("student/{studentId:int}")]
    public async Task<IActionResult> GetStudentEnrollments(int studentId, [FromQuery] int? semesterId = null, [FromQuery] EnrollmentStatus? status = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetStudentEnrollmentsQuery(studentId, semesterId, status),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("course/{courseId:int}/semester/{semesterId:int}/roster")]
    public async Task<IActionResult> GetCourseRoster(int courseId, int semesterId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetCourseRosterQuery(courseId, semesterId),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("stats/semester/{semesterId:int}")]
    public async Task<IActionResult> GetStats(int semesterId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEnrollmentStatsQuery(semesterId),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost("enroll")]
    public async Task<IActionResult> Enroll([FromBody] EnrollStudentCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Student enrolled successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost("drop")]
    public async Task<IActionResult> Drop([FromBody] DropEnrollmentCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Enrollment dropped successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }
}