using AutoMapper;
using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Schedules.Queries.GetAllSchedules;

public class GetAllSchedulesQueryHandler : IRequestHandler<GetAllSchedulesQuery, Result<IReadOnlyList<ScheduleDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllSchedulesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<ScheduleDto>>> Handle(GetAllSchedulesQuery request, CancellationToken cancellationToken)
    {
        var schedules = await _unitOfWork.Schedules
            .GetFilteredAsync(
                request.SemesterId,
                request.DepartmentId,
                request.ProfessorId,
                request.ClassroomId,
                request.Day,
                request.PageIndex,
                request.PageSize,
                cancellationToken);

        return Result.Success(_mapper.Map<IReadOnlyList<ScheduleDto>>(schedules));
    }
}
