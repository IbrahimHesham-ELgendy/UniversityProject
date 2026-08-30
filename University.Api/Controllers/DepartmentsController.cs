using MediatR;
using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.Application.Features.Departments.Commands.CreateDepartment;
using University.Application.Features.Departments.Commands.DeleteDepartment;
using University.Application.Features.Departments.Commands.UpdateDepartment;
using University.Application.Features.Departments.Queries.GetAllDepartments;
using University.Application.Features.Departments.Queries.GetDepartmentById;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IMediator _mediator;
    public DepartmentsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] int? facultyId = null, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAllDepartmentsQuery(pageIndex, pageSize, facultyId),
            cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetDepartmentByIdQuery(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value))
            : NotFound(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById),
                new { id = result.Value!.Id },
                ApiResponse<object>.Ok(result.Value,
                    "Department created successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDepartmentCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest(ApiResponse<object>.Fail(
                "ID in URL does not match ID in request body."));

        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Department updated successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteDepartmentCommand(id), cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok("Department deleted successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }
}
