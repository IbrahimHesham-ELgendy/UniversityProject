using AutoMapper;
using MediatR;
using University.Application.DTOs.Enrollment;
using University.Core.Common;
using University.Core.Enums;
using University.Core.Interfaces;

namespace University.Application.Features.Enrollment.Commands.EnrollStudent;

public class EnrollStudentCommandHandler : IRequestHandler<EnrollStudentCommand, Result<EnrollmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EnrollStudentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<EnrollmentDto>> Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
    {
        //  Load Entities. 
        var student = await _unitOfWork.Students.GetByIdWithDetailsAsync(request.StudentId, cancellationToken);
        if (student is null)
            return Result.Failure<EnrollmentDto>(
                $"Student with ID {request.StudentId} not found.");

        var course = await _unitOfWork.Courses.GetByIdWithDetailsAsync(request.CourseId, cancellationToken);
        if (course is null)
            return Result.Failure<EnrollmentDto>(
                $"Course with ID {request.CourseId} not found.");

        var semester = await _unitOfWork.Semesters.GetByIdAsync(request.SemesterId, cancellationToken);
        if (semester is null)
            return Result.Failure<EnrollmentDto>(
                $"Semester with ID {request.SemesterId} not found.");

        // Student Status Check.
        if (student.Status != StudentStatus.Active)
            return Result.Failure<EnrollmentDto>(
                $"Student is {student.Status} and cannot enroll in courses.");

        // Semester Active Check. 
        if (!semester.IsActive)
            return Result.Failure<EnrollmentDto>(
                "Cannot enroll in an inactive semester.");

        //  Registration Period Check.
        var now = DateTime.UtcNow;
        if (now < semester.RegistrationStartDate)
            return Result.Failure<EnrollmentDto>(
                $"Registration period has not started yet. " +
                $"Registration opens on {semester.RegistrationStartDate:dd MMM yyyy}.");

        if (now > semester.RegistrationEndDate)
            return Result.Failure<EnrollmentDto>(
                $"Registration period has ended. " +
                $"It closed on {semester.RegistrationEndDate:dd MMM yyyy}.");

        // Course Belongs to Active Semester.
        if (course.SemesterId != request.SemesterId)
            return Result.Failure<EnrollmentDto>(
                "Course does not belong to the specified semester.");

        // Already Enrolled Check.
        var alreadyEnrolled = await _unitOfWork.Enrollments
            .IsStudentEnrolledAsync(
                request.StudentId,
                request.CourseId,
                request.SemesterId,
                cancellationToken);

        if (alreadyEnrolled)
            return Result.Failure<EnrollmentDto>(
                "Student is already enrolled in this course for this semester.");

        // Re-enrollment Check (Failed before).
        var hasCompletedBefore = await _unitOfWork.Enrollments
            .HasCompletedCourseAsync(
                request.StudentId,
                request.CourseId,
                cancellationToken);

        if (hasCompletedBefore)
            return Result.Failure<EnrollmentDto>(
                "Student has already successfully completed this course.");

        // Credit Hours Limit Check (Max 18).
        var currentCreditHours = await _unitOfWork.Enrollments
            .GetTotalCreditHoursAsync(
                request.StudentId,
                request.SemesterId,
                cancellationToken);

        if (currentCreditHours + course.CreditHours > 18)
            return Result.Failure<EnrollmentDto>(
                $"Enrolling in this course ({course.CreditHours} credit hours) " +
                $"would exceed the maximum of 18 credit hours per semester. " +
                $"Current total: {currentCreditHours} credit hours.");

        // Prerequisites Check.
        var prerequisitesMet = await _unitOfWork.Courses
            .HasCompletedPrerequisitesAsync(
                request.StudentId,
                request.CourseId,
                cancellationToken);

        if (!prerequisitesMet)
        {
            var prerequisites = await _unitOfWork.Courses
                .GetPrerequisitesAsync(request.CourseId, cancellationToken);

            var completedCourseIds = student.Enrollments
                .Where(e => e.Status == EnrollmentStatus.Completed && e.Grade >= 60)
                .Select(e => e.CourseId)
                .ToHashSet();

            var missingPrereqs = prerequisites
                .Where(p => !completedCourseIds.Contains(p.Id))
                .Select(p => $"{p.Code} - {p.Title}")
                .ToList();

            return Result.Failure<EnrollmentDto>(
                $"Student has not completed the required prerequisites: " +
                $"{string.Join(", ", missingPrereqs)}.");
        }

        // Course Capacity Check.
        var enrolledCount = await _unitOfWork.Courses
            .GetEnrolledCountAsync(
                request.CourseId,
                request.SemesterId,
                cancellationToken);

        if (enrolledCount >= course.Capacity)
            return Result.Failure<EnrollmentDto>(
                $"Course '{course.Code} - {course.Title}' is full. " +
                $"Maximum capacity ({course.Capacity}) has been reached.");

        // GPA Check (Probation Block).
        if (student.GPA > 0 && student.GPA < 1.0m)
            return Result.Failure<EnrollmentDto>(
                $"Student GPA ({student.GPA:F2}) is below the minimum required (1.0). " +
                $"Please contact the department advisor.");

        // Create Enrollment.
        var enrollment = new Core.Entities.Enrollment
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            SemesterId = request.SemesterId,
            EnrollDate = DateTime.UtcNow,
            Status = EnrollmentStatus.Active,
            Grade = null
        };

        await _unitOfWork.Enrollments.AddAsync(enrollment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await _unitOfWork.Enrollments
            .GetAsync(request.StudentId, request.CourseId,
                request.SemesterId, cancellationToken);

        return Result.Success(_mapper.Map<EnrollmentDto>(created!));
    }
}
