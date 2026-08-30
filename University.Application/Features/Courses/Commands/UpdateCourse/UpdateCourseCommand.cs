using MediatR;
using University.Application.DTOs.Course;
using University.Core.Common;

namespace University.Application.Features.Courses.Commands.UpdateCourse
{
    public record UpdateCourseCommand(
        int Id,
        string Code,
        string Title,
        string? Description,
        int CreditHours,
        int Capacity,
        int DepartmentId,
        int SemesterId,
        List<int> PrerequisiteIds
        ) : IRequest<Result<CourseDto>>;
}
