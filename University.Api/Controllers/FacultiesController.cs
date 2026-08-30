using MediatR;
using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.Application.Features.Faculties.Commands.CreateFaculty;
using University.Application.Features.Faculties.Commands.DeleteFaculty;
using University.Application.Features.Faculties.Commands.UpdateFaculty;
using University.Application.Features.Faculties.Queries.GetAllFaculties;
using University.Application.Features.Faculties.Queries.GetFacultyById;

namespace University.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FacultiesController : ControllerBase
{
    private readonly IMediator _mediator;
    public FacultiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAllFacultiesQuery(pageIndex, pageSize), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetFacultyByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFacultyCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById),
                new { id = result.Value!.Id },
                ApiResponse<object>.Ok(result.Value,
                    "Faculty created successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFacultyCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest(ApiResponse<object>.Fail(
                "ID in URL does not match ID in request body."));

        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Faculty updated successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteFacultyCommand(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Faculty deleted successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }
}
