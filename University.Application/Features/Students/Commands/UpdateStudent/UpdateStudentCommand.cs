using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Students.Commands.UpdateStudent;

public record UpdateStudentCommand(int Id,
                                   string FirstName,
                                   string LastName,
                                   string PhoneNumber,
                                   string? Address,
                                   StudentLevel Level,
                                   int DepartmentId
                                   ) : IRequest<Result<StudentDto>>;
