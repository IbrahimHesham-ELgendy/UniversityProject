using MediatR;
using University.Application.DTOs.Department;
using University.Core.Common;

namespace University.Application.Features.Departments.Commands.CreateDepartment
{
    public record CreateDepartmentCommand(
        string Name,
        string? Description,
        int FacultyId
        ) : IRequest<Result<DepartmentDto>>;
}
