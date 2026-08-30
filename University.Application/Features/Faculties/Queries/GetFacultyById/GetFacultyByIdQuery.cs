using MediatR;
using University.Application.DTOs.Faculty;
using University.Core.Common;

namespace University.Application.Features.Faculties.Queries.GetFacultyById
{
    public record GetFacultyByIdQuery(int Id) : IRequest<Result<FacultyDto>>;
}
