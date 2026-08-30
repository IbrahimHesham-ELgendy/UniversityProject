using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;

namespace University.Application.Features.Semesters.Commands.ActivateSemester
{
    public record ActivateSemesterCommand(int Id) : IRequest<Result<SemesterDto>>;
}
