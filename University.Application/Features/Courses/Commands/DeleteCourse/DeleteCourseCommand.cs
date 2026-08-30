using MediatR;
using University.Core.Common;

namespace University.Application.Features.Courses.Commands.DeleteCourse
{
    public record DeleteCourseCommand(int Id) : IRequest<Result>;
}
