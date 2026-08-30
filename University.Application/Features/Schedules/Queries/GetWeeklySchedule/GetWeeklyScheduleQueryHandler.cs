using AutoMapper;
using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Schedules.Queries.GetWeeklySchedule;

public class GetWeeklyScheduleQueryHandler : IRequestHandler<GetWeeklyScheduleQuery, Result<IReadOnlyList<WeeklyScheduleDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetWeeklyScheduleQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<WeeklyScheduleDto>>> Handle(GetWeeklyScheduleQuery request, CancellationToken cancellationToken)
    {
        var semester = await _unitOfWork.Semesters
            .GetByIdAsync(request.SemesterId, cancellationToken);

        if (semester is null)
            return Result.Failure<IReadOnlyList<WeeklyScheduleDto>>(
                $"Semester with ID {request.SemesterId} not found.");

        var schedules = await _unitOfWork.Schedules
            .GetFilteredAsync(
                semesterId: request.SemesterId,
                departmentId: request.DepartmentId,
                professorId: null,
                classroomId: null,
                day: null,
                pageIndex: 1,
                pageSize: int.MaxValue,
                cancellationToken: cancellationToken);

        var weeklySchedule = schedules
            .GroupBy(s => s.Day)
            .OrderBy(g => g.Key)
            .Select(g => new WeeklyScheduleDto
            {
                Day = g.Key,
                Slots = g.OrderBy(s => s.StartTime)
                         .Select(s => _mapper.Map<ScheduleDto>(s))
                         .ToList()
            })
            .ToList();

        return Result.Success<IReadOnlyList<WeeklyScheduleDto>>(weeklySchedule);
    }
}
