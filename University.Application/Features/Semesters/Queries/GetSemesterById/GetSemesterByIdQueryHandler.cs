using AutoMapper;
using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Semesters.Queries.GetSemesterById
{
    public class GetSemesterByIdQueryHandler : IRequestHandler<GetSemesterByIdQuery, Result<SemesterDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetSemesterByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<SemesterDto>> Handle(GetSemesterByIdQuery request, CancellationToken cancellationToken)
        {
            var semester = await _unitOfWork.Semesters.GetByIdAsync(request.Id, cancellationToken);
            if (semester is null)
                return Result.Failure<SemesterDto>(
                    $"Semester with ID {request.Id} not found.");

            return Result.Success(_mapper.Map<SemesterDto>(semester));
        }
    }
}
