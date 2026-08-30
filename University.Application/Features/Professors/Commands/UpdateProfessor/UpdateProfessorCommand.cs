using MediatR;
using University.Application.DTOs.Professor;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Professors.Commands.UpdateProfessor
{
    public record UpdateProfessorCommand(
        int Id,
        string FirstName,
        string LastName,
        string PhoneNumber,
        string? Address,
        string Specialization,
        decimal Salary,
        ProfessorRank Rank,
        int DepartmentId
        ) : IRequest<Result<ProfessorDto>>;
}
