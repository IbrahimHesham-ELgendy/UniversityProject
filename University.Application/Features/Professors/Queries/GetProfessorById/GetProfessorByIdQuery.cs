using MediatR;
using University.Application.DTOs.Professor;
using University.Core.Common;

namespace University.Application.Features.Professors.Queries.GetProfessorById;

public record GetProfessorByIdQuery(int Id) : IRequest<Result<ProfessorDetailsDto>>;
