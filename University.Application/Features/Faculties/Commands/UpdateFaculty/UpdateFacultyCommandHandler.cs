using AutoMapper;
using MediatR;
using University.Application.DTOs.Faculty;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Faculties.Commands.UpdateFaculty
{
    public class UpdateFacultyCommandHandler : IRequestHandler<UpdateFacultyCommand, Result<FacultyDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateFacultyCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<FacultyDto>> Handle(UpdateFacultyCommand request, CancellationToken cancellationToken)
        {
            var faculty = await _unitOfWork.Faculties.GetByIdAsync(request.Id, cancellationToken);
            if (faculty == null)
            {
                return Result.Failure<FacultyDto>($"Faculty with ID {request.Id} not found.");
            }

            var nameExists = await _unitOfWork.Faculties.NameExistsAsync(request.Name, request.Id, cancellationToken);
            if (nameExists)
            {
                return Result.Failure<FacultyDto>($"Faculty with name '{request.Name}' already exists.");
            }

            _mapper.Map(request, faculty);
            faculty.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Faculties.Update(faculty);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<FacultyDto>(faculty));
        }
    }
}
