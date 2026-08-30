using AutoMapper;
using MediatR;
using University.Application.DTOs.Faculty;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Faculties.Queries.GetAllFaculties
{
    public class GetAllFacultiesQueryHandler
    : IRequestHandler<GetAllFacultiesQuery, Result<IReadOnlyList<FacultyDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetAllFacultiesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<FacultyDto>>> Handle(
            GetAllFacultiesQuery request, CancellationToken cancellationToken)
        {
            var faculties = await _unitOfWork.Faculties
                .ListPagedAsync(request.PageIndex, request.PageSize, cancellationToken);

            return Result.Success(_mapper.Map<IReadOnlyList<FacultyDto>>(faculties));
        }
    }
}
