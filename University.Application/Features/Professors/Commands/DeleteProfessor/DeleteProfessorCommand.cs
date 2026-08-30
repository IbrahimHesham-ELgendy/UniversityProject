using MediatR;
using University.Core.Common;

namespace University.Application.Features.Professors.Commands.DeleteProfessor
{
    public record DeleteProfessorCommand(int Id) : IRequest<Result>;
}
