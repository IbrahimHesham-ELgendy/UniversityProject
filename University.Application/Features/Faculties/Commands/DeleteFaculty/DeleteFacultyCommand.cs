using MediatR;
using University.Core.Common;

namespace University.Application.Features.Faculties.Commands.DeleteFaculty
{
    public record DeleteFacultyCommand(int Id) : IRequest<Result>;

}
