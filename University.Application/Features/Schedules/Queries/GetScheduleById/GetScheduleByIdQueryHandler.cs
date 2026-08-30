using AutoMapper;
using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Schedules.Queries.GetScheduleById;

public class GetScheduleByIdQueryHandler : IRequestHandler<GetScheduleByIdQuery, Result<ScheduleDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetScheduleByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ScheduleDto>> Handle(GetScheduleByIdQuery request, CancellationToken cancellationToken)
    {
        var schedule = await _unitOfWork.Schedules
            .GetByIdWithDetailsAsync(request.Id, cancellationToken);

        if (schedule is null)
            return Result.Failure<ScheduleDto>(
                $"Schedule with ID {request.Id} not found.");

        return Result.Success(_mapper.Map<ScheduleDto>(schedule));
    }
}
