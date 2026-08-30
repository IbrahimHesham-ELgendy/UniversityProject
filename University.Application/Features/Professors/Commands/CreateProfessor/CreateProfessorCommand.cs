using MediatR;
using University.Application.DTOs.Professor;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Professors.Commands.CreateProfessor
{
    public record CreateProfessorCommand(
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
        ) : IRequest<Result<ProfessorDto>>;
}
