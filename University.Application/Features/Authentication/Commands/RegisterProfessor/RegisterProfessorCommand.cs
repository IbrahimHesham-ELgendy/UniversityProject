using MediatR;
using University.Application.DTOs.Authentication;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Authentication.Commands.RegisterProfessor;

public record RegisterProfessorCommand(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Password,
    DateTime DateOfBirth,
    Gender Gender,
    string? Address,
    string Specialization,
    decimal Salary,
    DateTime HireDate,
    ProfessorRank Rank,
    int DepartmentId
) : IRequest<Result<AuthResponseDto>>;
