using MediatR;
using University.Core.Common;

namespace University.Application.Features.Schedules.Commands.DeleteSchedule;

public record DeleteScheduleCommand(int Id) : IRequest<Result>;
