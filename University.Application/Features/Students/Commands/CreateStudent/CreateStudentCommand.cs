using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Students.Commands.CreateStudent;

public record CreateStudentCommand(string FirstName,
                                   string LastName,
                                   string Email,
                                   string PhoneNumber,
                                   string Password,
                                   string NationalId,
                                   DateTime DateOfBirth,
                                   Gender Gender,
                                   string? Address,
                                   StudentLevel Level,
                                   DateTime EnrollmentDate,
                                   int DepartmentId) : IRequest<Result<StudentDto>>;
