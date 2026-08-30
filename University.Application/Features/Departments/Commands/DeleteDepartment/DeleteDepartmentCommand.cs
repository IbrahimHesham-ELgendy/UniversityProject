using MediatR;
using University.Core.Common;

namespace University.Application.Features.Departments.Commands.DeleteDepartment
{
    public record DeleteDepartmentCommand(int Id) : IRequest<Result>;
}
