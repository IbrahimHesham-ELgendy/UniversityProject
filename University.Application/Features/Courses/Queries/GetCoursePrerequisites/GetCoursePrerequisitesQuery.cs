using MediatR;
using University.Application.DTOs.Course;
using University.Core.Common;

namespace University.Application.Features.Courses.Queries.GetCoursePrerequisites
{
    public record GetCoursePrerequisitesQuery(int CourseId) : IRequest<Result<IReadOnlyList<CourseSummaryDto>>>;
}
