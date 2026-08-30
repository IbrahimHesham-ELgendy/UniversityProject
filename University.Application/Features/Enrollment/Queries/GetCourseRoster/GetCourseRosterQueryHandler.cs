using AutoMapper;
using MediatR;
using University.Application.DTOs.Course;
using University.Application.DTOs.Enrollment;
using University.Core.Common;
using University.Core.Enums;
using University.Core.Interfaces;

namespace University.Application.Features.Enrollment.Queries.GetCourseRoster;

public class GetCourseRosterQueryHandler : IRequestHandler<GetCourseRosterQuery, Result<CourseRosterDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCourseRosterQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<CourseRosterDto>> Handle(GetCourseRosterQuery request, CancellationToken cancellationToken)
    {
        var course = await _unitOfWork.Courses
            .GetByIdWithDetailsAsync(request.CourseId, cancellationToken);

        if (course is null)
            return Result.Failure<CourseRosterDto>(
                $"Course with ID {request.CourseId} not found.");

        var enrollments = await _unitOfWork.Enrollments
            .GetByCourseAndSemesterAsync(
                request.CourseId,
                request.SemesterId,
                cancellationToken);

        var activeEnrollments = enrollments
            .Where(e => e.Status == EnrollmentStatus.Active)
            .ToList();

        var roster = new CourseRosterDto
        {
            CourseId = course.Id,
            CourseCode = course.Code,
            CourseTitle = course.Title,
            Capacity = course.Capacity,
            EnrolledCount = activeEnrollments.Count,
            AvailableSeats = course.Capacity - activeEnrollments.Count,
            Enrollments = _mapper.Map<ICollection<EnrollmentDto>>(activeEnrollments)
        };

        return Result.Success(roster);
    }
}
