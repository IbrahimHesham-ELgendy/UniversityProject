using MediatR;
using University.Application.DTOs.Enrollment;
using University.Core.Common;
using University.Core.Enums;
using University.Core.Interfaces;

namespace University.Application.Features.Enrollment.Queries.GetEnrollmentStats;

public class GetEnrollmentStatsQueryHandler : IRequestHandler<GetEnrollmentStatsQuery, Result<EnrollmentStatsDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEnrollmentStatsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EnrollmentStatsDto>> Handle(GetEnrollmentStatsQuery request, CancellationToken cancellationToken)
    {
        var semester = await _unitOfWork.Semesters
            .GetByIdAsync(request.SemesterId, cancellationToken);

        if (semester is null)
            return Result.Failure<EnrollmentStatsDto>(
                $"Semester with ID {request.SemesterId} not found.");

        var enrollments = await _unitOfWork.Enrollments
            .GetBySemesterAsync(request.SemesterId, cancellationToken);

        var courses = await _unitOfWork.Courses
            .GetFilteredAsync(null, request.SemesterId, null, 1, int.MaxValue,
                cancellationToken);

        var gradedEnrollments = enrollments
            .Where(e => e.Grade.HasValue)
            .ToList();

        var stats = new EnrollmentStatsDto
        {
            SemesterId = semester.Id,
            SemesterName = semester.Name,
            TotalEnrollments = enrollments.Count,
            ActiveEnrollments = enrollments.Count(e =>
                e.Status == EnrollmentStatus.Active),
            DroppedEnrollments = enrollments.Count(e =>
                e.Status == EnrollmentStatus.Dropped),
            CompletedEnrollments = enrollments.Count(e =>
                e.Status == EnrollmentStatus.Completed),
            FailedEnrollments = enrollments.Count(e =>
                e.Status == EnrollmentStatus.Failed),
            AverageGrade = gradedEnrollments.Any()
                ? Math.Round(
                    (double)gradedEnrollments.Average(e => e.Grade!.Value), 2)
                : 0,
            FullCourses = courses.Count(c =>
                c.Enrollments.Count(e =>
                    e.Status == EnrollmentStatus.Active) >= c.Capacity),
            CoursesWithAvailableSeats = courses.Count(c =>
                c.Enrollments.Count(e =>
                    e.Status == EnrollmentStatus.Active) < c.Capacity)
        };

        return Result.Success(stats);
    }
}
