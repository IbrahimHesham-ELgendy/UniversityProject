using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;

namespace University.Application.Features.Schedules.Queries.GetScheduleById;

public record GetScheduleByIdQuery(int Id) : IRequest<Result<ScheduleDto>>;
