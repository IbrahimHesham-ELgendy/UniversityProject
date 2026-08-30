using AutoMapper;
using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Semesters.Queries.GetActiveSemester
{
    public class GetActiveSemesterQueryHandler : IRequestHandler<GetActiveSemesterQuery, Result<SemesterDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetActiveSemesterQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<SemesterDto>> Handle(GetActiveSemesterQuery request, CancellationToken cancellationToken)
        {
            var semester = await _unitOfWork.Semesters.GetActiveSemesterAsync(cancellationToken);
            if (semester is null)
            {
                return Result.Failure<SemesterDto>("No active semester found.");
            }

            return Result.Success(_mapper.Map<SemesterDto>(semester));
        }
    }
}
