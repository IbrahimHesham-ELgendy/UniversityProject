using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Semesters.Queries.GetAllSemesters
{
    public record GetAllSemestersQuery(

        int PageIndex = 1,
        int PageSize = 10,
        bool? IsActive = null,
        SemesterType? Type = null
        ) : IRequest<Result<IReadOnlyList<SemesterDto>>>;
}
