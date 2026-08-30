using MediatR;
using University.Application.DTOs.Authentication;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Authentication.Commands.RegisterStudent;

public record RegisterStudentCommand(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Password,
    string NationalId,
    DateTime DateOfBirth,
    Gender Gender,
    string? Address,
    StudentLevel Level,
    DateTime EnrollmentDate,
    int DepartmentId
) : IRequest<Result<AuthResponseDto>>;
