using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;

namespace University.Application.Features.Semesters.Queries.GetActiveSemester
{
    public record GetActiveSemesterQuery : IRequest<Result<SemesterDto>>;
}
