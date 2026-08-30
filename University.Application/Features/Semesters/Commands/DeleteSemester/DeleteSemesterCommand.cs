using MediatR;
using University.Core.Common;

namespace University.Application.Features.Semesters.Commands.DeleteSemester
{
    public record DeleteSemesterCommand(int Id) : IRequest<Result>;
}
