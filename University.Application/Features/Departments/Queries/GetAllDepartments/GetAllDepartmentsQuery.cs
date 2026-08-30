using MediatR;
using University.Application.DTOs.Department;
using University.Core.Common;

namespace University.Application.Features.Departments.Queries.GetAllDepartments
{
    public record GetAllDepartmentsQuery(
        int PageIndex = 1,
        int PageSize = 10,
        int? FacultyId = null
        ) : IRequest<Result<IReadOnlyList<DepartmentDto>>>;
}
