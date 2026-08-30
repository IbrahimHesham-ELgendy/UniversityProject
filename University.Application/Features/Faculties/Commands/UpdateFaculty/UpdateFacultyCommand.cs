using MediatR;
using University.Application.DTOs.Faculty;
using University.Core.Common;

namespace University.Application.Features.Faculties.Commands.UpdateFaculty
{
    public record UpdateFacultyCommand(
        int Id,
        string Name,
        string Dean,
        string? Description
        ) : IRequest<Result<FacultyDto>>;
}
