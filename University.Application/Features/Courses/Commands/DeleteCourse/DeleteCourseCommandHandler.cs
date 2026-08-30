using MediatR;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Courses.Commands.DeleteCourse
{
    public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteCourseCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(request.Id, cancellationToken);
            if (course is null)
            {
                return Result.Failure($"Course with ID {request.Id} not found.");
            }

            var hasEnrollments = await _unitOfWork.Courses.HasEnrollmentsAsync(request.Id, cancellationToken);
            if (hasEnrollments)
            {
                return Result.Failure("Cannot delete course that has student enrollments.");
            }

            var isPrerequisite = await _unitOfWork.Courses.IsPrerequisiteForAnotherCourseAsync(request.Id, cancellationToken);
            if (isPrerequisite)
            {
                return Result.Failure("Cannot delete course that is a prerequisite for other courses. " +
                                      "Remove it from prerequisites first.");
            }

            course.IsDeleted = true;
            course.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Courses.Update(course);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();

        }
    }
}
