using AutoMapper;
using MediatR;
using University.Application.DTOs.Enrollment;
using University.Core.Common;
using University.Core.Enums;
using University.Core.Interfaces;

namespace University.Application.Features.Enrollment.Commands.AssignGrade;

public class AssignGradeCommandHandler : IRequestHandler<AssignGradeCommand, Result<EnrollmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AssignGradeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<EnrollmentDto>> Handle(AssignGradeCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _unitOfWork.Enrollments
            .GetAsync(request.StudentId, request.CourseId,
                request.SemesterId, cancellationToken);

        if (enrollment is null)
            return Result.Failure<EnrollmentDto>("Enrollment not found.");

        // Business Rule => Can only grade Active enrollments.
        if (enrollment.Status != EnrollmentStatus.Active)
            return Result.Failure<EnrollmentDto>(
                $"Cannot assign grade to enrollment with status '{enrollment.Status}'.");

        // Business Rule => Cannot assign grade while semester is still open.
        var semester = await _unitOfWork.Semesters
            .GetByIdAsync(request.SemesterId, cancellationToken);

        if (semester is null)
            return Result.Failure<EnrollmentDto>("Semester not found.");

        if (DateTime.UtcNow < semester.StartDate)
            return Result.Failure<EnrollmentDto>(
                "Cannot assign grades before the semester starts.");

        // Business Rule => Grade cannot be modified after semester is closed
        if (!semester.IsActive && enrollment.Grade.HasValue)
            return Result.Failure<EnrollmentDto>(
                "Cannot modify grade after the semester has been closed.");

        // Assign Grade & Update Status
        enrollment.Grade = request.Grade;
        enrollment.Status = request.Grade >= 60
            ? EnrollmentStatus.Completed
            : EnrollmentStatus.Failed;

        _unitOfWork.Enrollments.Update(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Trigger GPA recalculation for the student
        var student = await _unitOfWork.Students
            .GetByIdAsync(request.StudentId, cancellationToken);

        if (student is not null)
        {
            var allGradedEnrollments = await _unitOfWork.Enrollments
                .GetByStudentIdAsync(request.StudentId, cancellationToken);

            var graded = allGradedEnrollments
                .Where(e => e.Status == EnrollmentStatus.Completed && e.Grade.HasValue)
                .ToList();

            if (graded.Any())
            {
                var totalWeighted = graded.Sum(e => e.Grade!.Value * e.Course.CreditHours);
                var totalHours = graded.Sum(e => e.Course.CreditHours);

                // Convert percentage to 4.0 scale
                student.GPA = Math.Round((totalWeighted / totalHours) / 25, 2);

                // Business Rule: GPA < 1.0 → Auto Suspend
                if (student.GPA < 1.0m)
                    student.Status = StudentStatus.Suspended;

                student.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.Students.Update(student);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        var updated = await _unitOfWork.Enrollments
            .GetAsync(request.StudentId, request.CourseId,
                request.SemesterId, cancellationToken);

        return Result.Success(_mapper.Map<EnrollmentDto>(updated!));
    }
}
