using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Students.Commands.ChangeStudentStatus;

public record ChangeStudentStatusCommand(int Id, StudentStatus NewStatus) : IRequest<Result<StudentDto>>;
