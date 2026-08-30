using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;

namespace University.Application.Features.Professors.Queries.GetProfessorSchedule;

public record GetProfessorScheduleQuery(int ProfessorId, int? SemesterId = null) : IRequest<Result<IReadOnlyList<ScheduleSummaryDto>>>;
