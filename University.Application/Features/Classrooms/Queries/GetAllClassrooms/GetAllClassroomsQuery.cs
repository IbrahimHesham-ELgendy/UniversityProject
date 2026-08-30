using MediatR;
using University.Application.DTOs.Classroom;
using University.Core.Common;

namespace University.Application.Features.Classrooms.Queries.GetAllClassrooms
{
    public record GetAllClassroomsQuery(
        int PageIndex = 1,
        int PageSize = 10,
        string? Building = null,
        int? MinCapacity = null
        ) : IRequest<Result<IReadOnlyList<ClassroomDto>>>;
}
