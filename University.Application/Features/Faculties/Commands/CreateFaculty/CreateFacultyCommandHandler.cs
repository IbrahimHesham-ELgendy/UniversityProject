using AutoMapper;
using MediatR;
using University.Application.DTOs.Faculty;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Interfaces;

namespace University.Application.Features.Faculties.Commands.CreateFaculty
{
    public class CreateFacultyCommandHandler : IRequestHandler<CreateFacultyCommand, Result<FacultyDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateFacultyCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<FacultyDto>> Handle(CreateFacultyCommand request, CancellationToken cancellationToken)
        {
            var nameExists = await _unitOfWork.Faculties.NameExistsAsync(request.Name, null, cancellationToken);
            if (nameExists)
            {
                return Result.Failure<FacultyDto>("$\"Faculty with name '{request.Name}' already exists.\"");
            }

            var faculty = _mapper.Map<Faculty>(request);

            await _unitOfWork.Faculties.AddAsync(faculty, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<FacultyDto>(faculty));
        }
    }
}
