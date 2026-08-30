using MediatR;
using University.Application.DTOs.Classroom;
using University.Core.Common;

namespace University.Application.Features.Classrooms.Queries.GetAvailableClassrooms
{
    public record GetAvailableClassroomsQuery(
        DayOfWeek Day,
        TimeOnly StartTime,
        TimeOnly EndTime,
        int? MinCapacity = null
        ) : IRequest<Result<IReadOnlyList<ClassroomDto>>>;
}
