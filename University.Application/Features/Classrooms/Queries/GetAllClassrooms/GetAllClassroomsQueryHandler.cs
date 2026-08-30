using AutoMapper;
using MediatR;
using University.Application.DTOs.Classroom;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Classrooms.Queries.GetAllClassrooms
{
    public class GetAllClassroomsQueryHandler : IRequestHandler<GetAllClassroomsQuery, Result<IReadOnlyList<ClassroomDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetAllClassroomsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<ClassroomDto>>> Handle(GetAllClassroomsQuery request, CancellationToken cancellationToken)
        {
            var classrooms = await _unitOfWork.Classrooms.GetFilteredAsync(request.Building,
                                                                           request.MinCapacity,
                                                                           request.PageIndex,
                                                                           request.PageSize,
                                                                           cancellationToken);

            return Result.Success(_mapper.Map<IReadOnlyList<ClassroomDto>>(classrooms));
        }
    }
}
