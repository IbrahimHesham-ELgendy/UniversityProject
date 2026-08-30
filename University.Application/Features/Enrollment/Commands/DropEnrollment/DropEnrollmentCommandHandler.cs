using MediatR;
using University.Core.Common;
using University.Core.Enums;
using University.Core.Interfaces;

namespace University.Application.Features.Enrollment.Commands.DropEnrollment;

public class DropEnrollmentCommandHandler : IRequestHandler<DropEnrollmentCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DropEnrollmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DropEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _unitOfWork.Enrollments
            .GetAsync(request.StudentId, request.CourseId,
                request.SemesterId, cancellationToken);

        if (enrollment is null)
            return Result.Failure("Enrollment not found.");

        // Business Rule => Can only drop Active enrollments.
        if (enrollment.Status != EnrollmentStatus.Active)
            return Result.Failure(
                $"Cannot drop an enrollment with status '{enrollment.Status}'. " +
                $"Only Active enrollments can be dropped.");

        // Business Rule => Cannot drop after registration period ends.
        var semester = await _unitOfWork.Semesters
            .GetByIdAsync(request.SemesterId, cancellationToken);

        if (semester is null)
            return Result.Failure("Semester not found.");

        var now = DateTime.UtcNow;
        if (now > semester.RegistrationEndDate)
            return Result.Failure(
                $"Drop period has ended. " +
                $"Courses can only be dropped before " +
                $"{semester.RegistrationEndDate:dd MMM yyyy}.");

        enrollment.Status = EnrollmentStatus.Dropped;

        _unitOfWork.Enrollments.Update(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
