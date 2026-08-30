using MediatR;
using University.Core.Common;

namespace University.Application.Features.Students.Commands.DeleteStudent;

public record DeleteStudentCommand(int Id) : IRequest<Result>;
