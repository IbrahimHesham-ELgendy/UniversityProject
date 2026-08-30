using AutoMapper;
using MediatR;
using University.Application.DTOs.Professor;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Professors.Queries.GetAllProfessors
{
    public class GetAllProfessorsQueryHandler : IRequestHandler<GetAllProfessorsQuery, Result<IReadOnlyList<ProfessorDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllProfessorsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<ProfessorDto>>> Handle(GetAllProfessorsQuery request, CancellationToken cancellationToken)
        {
            var professors = await _unitOfWork.Professors.GetFilteredAsync(request.DepartmentId,
                                                                           request.Rank,
                                                                           request.IsActive,
                                                                           request.PageIndex,
                                                                           request.PageSize,
                                                                           cancellationToken);

            return Result.Success(_mapper.Map<IReadOnlyList<ProfessorDto>>(professors));
        }
    }
}
