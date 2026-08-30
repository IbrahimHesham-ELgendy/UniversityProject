using MediatR;
using University.Application.DTOs.Faculty;
using University.Core.Common;

namespace University.Application.Features.Faculties.Commands.CreateFaculty
{
    public record CreateFacultyCommand(
        string Name,
        string Dean,
        string? Description
        ) : IRequest<Result<FacultyDto>>;
}
