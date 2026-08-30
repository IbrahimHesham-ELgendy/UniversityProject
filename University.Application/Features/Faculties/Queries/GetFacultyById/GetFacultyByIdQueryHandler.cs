using AutoMapper;
using MediatR;
using University.Application.DTOs.Faculty;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Faculties.Queries.GetFacultyById
{
    public class GetFacultyByIdQueryHandler : IRequestHandler<GetFacultyByIdQuery, Result<FacultyDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetFacultyByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<FacultyDto>> Handle(GetFacultyByIdQuery request, CancellationToken cancellationToken)
        {
            var faculty = await _unitOfWork.Faculties.GetByIdWithDepartmentsAsync(request.Id, cancellationToken);
            if (faculty == null)
            {
                return Result.Failure<FacultyDto>($"Faculty with ID {request.Id} not found.");
            }

            return Result.Success(_mapper.Map<FacultyDto>(faculty));
        }
    }
}
