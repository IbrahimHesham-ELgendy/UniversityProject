using AutoMapper;
using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Semesters.Queries.GetAllSemesters
{
    public class GetAllSemestersQueryHandler : IRequestHandler<GetAllSemestersQuery, Result<IReadOnlyList<SemesterDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetAllSemestersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<SemesterDto>>> Handle(
       GetAllSemestersQuery request, CancellationToken cancellationToken)
        {
            var semesters = await _unitOfWork.Semesters.GetFilteredAsync(request.IsActive,
                                                                         request.Type,
                                                                         request.PageIndex,
                                                                         request.PageSize,
                                                                         cancellationToken);

            return Result.Success(_mapper.Map<IReadOnlyList<SemesterDto>>(semesters));
        }
    }
}