using MediatR;
using University.Application.DTOs.Professor;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Professors.Queries.GetAllProfessors
{
    public record GetAllProfessorsQuery(int PageIndex = 1,
                                        int PageSize = 10,
                                        int? DepartmentId = null,
                                        ProfessorRank? Rank = null,
                                        bool? IsActive = null
                                        ) : IRequest<Result<IReadOnlyList<ProfessorDto>>>;
}
