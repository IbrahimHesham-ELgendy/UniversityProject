using AutoMapper;
using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Professors.Queries.GetProfessorSchedule;

public class GetProfessorScheduleQueryHandler : IRequestHandler<GetProfessorScheduleQuery, Result<IReadOnlyList<ScheduleSummaryDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProfessorScheduleQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<ScheduleSummaryDto>>> Handle(GetProfessorScheduleQuery request, CancellationToken cancellationToken)
    {
        var professor = await _unitOfWork.Professors.GetByIdAsync(request.ProfessorId, cancellationToken);
        if (professor is null)
        {
            return Result.Failure<IReadOnlyList<ScheduleSummaryDto>>($"Professor with ID {request.ProfessorId} not found.");
        }

        var semesterId = request.SemesterId;
        if (semesterId is null)
        {
            var activeSemester = await _unitOfWork.Semesters.GetActiveSemesterAsync(cancellationToken);
            if (activeSemester is null)
            {
                return Result.Failure<IReadOnlyList<ScheduleSummaryDto>>("No active semester found.");
            }
            semesterId = activeSemester.Id;
        }

        var schedules = await _unitOfWork.Schedules.GetByProfessorAndSemesterAsync(request.ProfessorId, semesterId.Value, cancellationToken);

        return Result.Success(_mapper.Map<IReadOnlyList<ScheduleSummaryDto>>(schedules));
    }
}
