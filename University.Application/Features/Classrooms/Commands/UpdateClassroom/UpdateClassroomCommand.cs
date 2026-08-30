using MediatR;
using University.Application.DTOs.Classroom;
using University.Core.Common;

namespace University.Application.Features.Classrooms.Commands.UpdateClassroom
{
    public record UpdateClassroomCommand(
        int Id,
        string Building,
        int Floor,
        string RoomNumber,
        int Capacity
        ) : IRequest<Result<ClassroomDto>>;
}
