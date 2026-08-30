using MediatR;
using University.Application.DTOs.Department;
using University.Core.Common;

namespace University.Application.Features.Departments.Queries.GetDepartmentById
{
    public record GetDepartmentByIdQuery(int Id) : IRequest<Result<DepartmentDetailsDto>>;
}
