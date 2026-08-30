using AutoMapper;
using MediatR;
using University.Application.DTOs.Classroom;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Classrooms.Queries.GetClassroomById
{
    public class GetClassroomByIdQueryHandler : IRequestHandler<GetClassroomByIdQuery, Result<ClassroomScheduleDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetClassroomByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<ClassroomScheduleDto>> Handle(GetClassroomByIdQuery request, CancellationToken cancellationToken)
        {
            var classroom = await _unitOfWork.Classrooms.GetByIdWithSchedulesAsync(request.Id, cancellationToken);
            if (classroom is null)
            {
                return Result.Failure<ClassroomScheduleDto>($"Classroom with ID {request.Id} not found.");
            }

            return Result.Success(_mapper.Map<ClassroomScheduleDto>(classroom));
        }
    }
}
