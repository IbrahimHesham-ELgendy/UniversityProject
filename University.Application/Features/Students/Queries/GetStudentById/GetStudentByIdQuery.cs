using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;

namespace University.Application.Features.Students.Queries.GetStudentById;

public record GetStudentByIdQuery(int Id) : IRequest<Result<StudentDetailsDto>>;
