using MediatR;
using University.Application.DTOs.Course;
using University.Core.Common;

namespace University.Application.Features.Courses.Queries.GetCourseById
{
    public record GetCourseByIdQuery(int Id) : IRequest<Result<CourseDetailsDto>>;
}
