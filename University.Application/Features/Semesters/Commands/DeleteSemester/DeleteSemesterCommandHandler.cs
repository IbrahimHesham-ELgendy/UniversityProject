using MediatR;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Semesters.Commands.DeleteSemester
{
    public class DeleteSemesterCommandHandler : IRequestHandler<DeleteSemesterCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteSemesterCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(DeleteSemesterCommand request, CancellationToken cancellationToken)
        {
            var semester = await _unitOfWork.Semesters.GetByIdAsync(request.Id, cancellationToken);
            if (semester == null)
            {
                return Result.Failure($"Semester with Id {request.Id} not found.");
            }

            var hasCourses = await _unitOfWork.Semesters.HasCoursesAsync(request.Id, cancellationToken);
            if (hasCourses)
            {
                return Result.Failure($"Cannot delete semester with Id {request.Id} because it has associated courses.");
            }

            var hasEnrollments = await _unitOfWork.Semesters.HasEnrollmentsAsync(request.Id, cancellationToken);
            if (hasEnrollments)
            {
                return Result.Failure($"Cannot delete semester with Id {request.Id} because it has associated enrollments.");
            }

            semester.IsDeleted = true;
            semester.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Semesters.Update(semester);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
