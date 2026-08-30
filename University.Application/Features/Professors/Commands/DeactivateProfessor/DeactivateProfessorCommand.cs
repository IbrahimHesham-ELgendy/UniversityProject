using MediatR;
using University.Core.Common;

namespace University.Application.Features.Professors.Commands.DeactivateProfessor
{
    public record DeactivateProfessorCommand(int Id) : IRequest<Result>;
}
