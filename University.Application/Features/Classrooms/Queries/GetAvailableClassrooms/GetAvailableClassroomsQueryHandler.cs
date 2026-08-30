using AutoMapper;
using MediatR;
using University.Application.DTOs.Classroom;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Classrooms.Queries.GetAvailableClassrooms
{
    public class GetAvailableClassroomsQueryHandler : IRequestHandler<GetAvailableClassroomsQuery, Result<IReadOnlyList<ClassroomDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetAvailableClassroomsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<ClassroomDto>>> Handle(GetAvailableClassroomsQuery request, CancellationToken cancellationToken)
        {
            if (request.StartTime >= request.EndTime)
            {
                return Result.Failure<IReadOnlyList<ClassroomDto>>("Start time must be before end time.");
            }

            var availableClassrooms = await _unitOfWork.Classrooms.GetAvailableAsync(request.Day,
                                                                                     request.StartTime,
                                                                                     request.EndTime,
                                                                                     request.MinCapacity,
                                                                                     cancellationToken);

            return Result.Success(_mapper.Map<IReadOnlyList<ClassroomDto>>(availableClassrooms));
        }
    }
}
