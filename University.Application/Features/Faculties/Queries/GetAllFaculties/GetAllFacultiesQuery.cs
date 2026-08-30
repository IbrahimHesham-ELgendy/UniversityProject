using MediatR;
using University.Application.DTOs.Faculty;
using University.Core.Common;

namespace University.Application.Features.Faculties.Queries.GetAllFaculties
{
    public record GetAllFacultiesQuery(int PageIndex, int PageSize) : IRequest<Result<IReadOnlyList<FacultyDto>>>;
}
