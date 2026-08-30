using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;

namespace University.Application.Features.Students.Commands.UpdateStudentGPA;

public record UpdateStudentGPACommand(int StudentId, int SemesterId) : IRequest<Result<StudentDto>>;
