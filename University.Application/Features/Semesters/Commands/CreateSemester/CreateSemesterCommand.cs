using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Semesters.Commands.CreateSemester
{
    public record CreateSemesterCommand(
        string Name,
        string AcademicYear,
        SemesterType Type,
        DateTime StartDate,
        DateTime EndDate,
        DateTime RegistrationStartDate,
        DateTime RegistrationEndDate
        ) : IRequest<Result<SemesterDto>>;
}
