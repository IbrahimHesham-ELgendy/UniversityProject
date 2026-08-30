using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;

namespace University.Application.Features.Semesters.Commands.CloseSemester
{
    public record CloseSemesterCommand(int Id) : IRequest<Result<SemesterDto>>;
}
