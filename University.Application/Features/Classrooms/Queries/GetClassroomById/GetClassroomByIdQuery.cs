using MediatR;
using University.Application.DTOs.Classroom;
using University.Core.Common;

namespace University.Application.Features.Classrooms.Queries.GetClassroomById
{
    public record GetClassroomByIdQuery(int Id) : IRequest<Result<ClassroomScheduleDto>>;
}
