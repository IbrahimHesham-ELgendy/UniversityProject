using MediatR;
using University.Core.Common;

namespace University.Application.Features.Classrooms.Commands.DeleteClassroom
{
    public record DeleteClassroomCommand(int Id) : IRequest<Result>;
}
