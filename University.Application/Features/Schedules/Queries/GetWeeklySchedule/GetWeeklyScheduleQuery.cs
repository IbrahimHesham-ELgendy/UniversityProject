using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;

namespace University.Application.Features.Schedules.Queries.GetWeeklySchedule;

public record GetWeeklyScheduleQuery(
    int SemesterId,
    int? DepartmentId = null
) : IRequest<Result<IReadOnlyList<WeeklyScheduleDto>>>;
