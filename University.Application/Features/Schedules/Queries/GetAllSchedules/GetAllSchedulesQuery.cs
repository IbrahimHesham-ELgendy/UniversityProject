using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;

namespace University.Application.Features.Schedules.Queries.GetAllSchedules;

public record GetAllSchedulesQuery(
    int PageIndex = 1,
    int PageSize = 10,
    int? SemesterId = null,
    int? DepartmentId = null,
    int? ProfessorId = null,
    int? ClassroomId = null,
    DayOfWeek? Day = null
) : IRequest<Result<IReadOnlyList<ScheduleDto>>>;
