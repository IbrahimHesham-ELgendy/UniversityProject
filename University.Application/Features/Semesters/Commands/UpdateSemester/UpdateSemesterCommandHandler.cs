using AutoMapper;
using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Semesters.Commands.UpdateSemester
{
    public class UpdateSemesterCommandHandler : IRequestHandler<UpdateSemesterCommand, Result<SemesterDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateSemesterCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<SemesterDto>> Handle(UpdateSemesterCommand request, CancellationToken cancellationToken)
        {
            var semester = await _unitOfWork.Semesters.GetByIdAsync(request.Id, cancellationToken);
            if (semester == null)
            {
                return Result.Failure<SemesterDto>($"Semester with Id {request.Id} not found.");
            }

            var hasEnrollments = await _unitOfWork.Semesters.HasEnrollmentsAsync(request.Id, cancellationToken);
            if (hasEnrollments)
            {
                var datesChanged = semester.StartDate != request.StartDate ||
                                   semester.EndDate != request.EndDate ||
                                   semester.RegistrationStartDate != request.RegistrationStartDate ||
                                   semester.RegistrationEndDate != request.RegistrationEndDate;
                if (datesChanged)
                {
                    return Result.Failure<SemesterDto>("Cannot modify semester dates after students have enrolled.");
                }
            }

            _mapper.Map(request, semester);
            semester.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Semesters.Update(semester);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<SemesterDto>(semester));
        }
    }
}
