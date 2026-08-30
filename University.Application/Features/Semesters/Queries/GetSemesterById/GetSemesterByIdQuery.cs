using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;

namespace University.Application.Features.Semesters.Queries.GetSemesterById
{
    public record GetSemesterByIdQuery(int Id) : IRequest<Result<SemesterDto>>;
}
