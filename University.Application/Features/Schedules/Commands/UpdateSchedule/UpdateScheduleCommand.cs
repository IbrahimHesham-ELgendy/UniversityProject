using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;

namespace University.Application.Features.Schedules.Commands.UpdateSchedule;

public record UpdateScheduleCommand(int Id,
                                    int CourseId,
                                    int ProfessorId,
                                    int ClassroomId,
                                    DayOfWeek Day,
                                    TimeOnly StartTime,
                                    TimeOnly EndTime
                                    ) : IRequest<Result<ScheduleDto>>;
