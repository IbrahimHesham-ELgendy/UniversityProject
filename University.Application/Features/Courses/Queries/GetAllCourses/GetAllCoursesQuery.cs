using MediatR;
using University.Application.DTOs.Course;
using University.Core.Common;

namespace University.Application.Features.Courses.Queries.GetAllCourses
{
    public record GetAllCoursesQuery(
        int PageIndex = 1,
        int PageSize = 10,
        int? DepartmentId = null,
        int? SemesterId = null,
        bool? IsFull = null
        ) : IRequest<Result<IReadOnlyList<CourseDto>>>;
}
