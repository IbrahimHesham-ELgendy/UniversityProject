using MediatR;
using University.Application.DTOs.Authentication;
using University.Core.Common;

namespace University.Application.Features.Authentication.Commands.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<Result<AuthResponseDto>>;
