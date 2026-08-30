using MediatR;
using University.Application.DTOs.Department;
using University.Core.Common;

namespace University.Application.Features.Departments.Commands.UpdateDepartment
{
    public record UpdateDepartmentCommand(
        int Id,
        string Name,
        string? Description,
        int FacultyId
        ) : IRequest<Result<DepartmentDto>>;
}
