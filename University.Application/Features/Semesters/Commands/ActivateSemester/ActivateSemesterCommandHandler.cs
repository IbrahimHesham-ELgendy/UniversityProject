using AutoMapper;
using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Semesters.Commands.ActivateSemester
{
    public class ActivateSemesterCommandHandler : IRequestHandler<ActivateSemesterCommand, Result<SemesterDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ActivateSemesterCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<SemesterDto>> Handle(ActivateSemesterCommand request, CancellationToken cancellationToken)
        {
            var semester = await _unitOfWork.Semesters.GetByIdAsync(request.Id, cancellationToken);
            if (semester == null)
            {
                return Result.Failure<SemesterDto>($"Semester with ID {request.Id} not found.");
            }

            if (semester.IsActive)
            {
                return Result.Failure<SemesterDto>($"Semester with ID {request.Id} is already active.");
            }

            var hasOpenSemester = await _unitOfWork.Semesters.HasOpenSemesterAsync(cancellationToken);
            if (hasOpenSemester)
            {
                return Result.Failure<SemesterDto>("Another semester is currently active. Close it first.");
            }

            semester.IsActive = true;
            semester.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Semesters.Update(semester);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<SemesterDto>(semester));
        }
    }
}
