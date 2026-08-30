using AutoMapper;
using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;
using University.Core.Enums;
using University.Core.Interfaces;

namespace University.Application.Features.Semesters.Commands.CloseSemester
{
    public class CloseSemesterCommandHandler : IRequestHandler<CloseSemesterCommand, Result<SemesterDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CloseSemesterCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<SemesterDto>> Handle(CloseSemesterCommand request, CancellationToken cancellationToken)
        {
            var semester = await _unitOfWork.Semesters.GetByIdAsync(request.Id, cancellationToken);
            if (semester == null)
            {
                return Result.Failure<SemesterDto>($"Semester with ID {request.Id} not found.");
            }

            if (!semester.IsActive)
            {
                return Result.Failure<SemesterDto>($"Semester with ID {request.Id} is already closed.");
            }

            var hasPendingGrades = await _unitOfWork.Enrollments
                .ExistsAsync(e => e.SemesterId == request.Id &&
                                  e.Status == EnrollmentStatus.Active &&
                                  e.Grade == null, cancellationToken);
            if (hasPendingGrades)
            {
                return Result.Failure<SemesterDto>("Cannot close semester while there are enrollments with pending grades.");
            }

            semester.IsActive = false;
            semester.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Semesters.Update(semester);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<SemesterDto>(semester));
        }
    }
}
