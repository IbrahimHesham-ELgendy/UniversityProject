using MediatR;
using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.Application.Features.Authentication.Commands.Login;
using University.Application.Features.Authentication.Commands.RegisterProfessor;
using University.Application.Features.Authentication.Commands.RegisterStudent;

namespace University.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Login successful."))
            : Unauthorized(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost("register/student")]
    public async Task<IActionResult> RegisterStudent(
        [FromBody] RegisterStudentCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Student registered successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }


    [HttpPost("register/professor")]
    public async Task<IActionResult> RegisterProfessor(
        [FromBody] RegisterProfessorCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return result.IsSuccess
            ? Ok(ApiResponse<object>.Ok(result.Value,
                "Professor registered successfully."))
            : BadRequest(ApiResponse<object>.Fail(result.Error!));
    }
}
