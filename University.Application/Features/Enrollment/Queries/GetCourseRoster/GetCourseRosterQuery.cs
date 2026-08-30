using MediatR;
using University.Application.DTOs.Course;
using University.Core.Common;

namespace University.Application.Features.Enrollment.Queries.GetCourseRoster;

public record GetCourseRosterQuery(
    int CourseId,
    int SemesterId
) : IRequest<Result<CourseRosterDto>>;
