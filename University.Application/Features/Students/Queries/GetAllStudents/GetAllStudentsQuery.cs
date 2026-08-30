using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Students.Queries.GetAllStudents;

public record GetAllStudentsQuery(int PageIndex = 1,
                                  int PageSize = 10,
                                  int? DepartmentId = null,
                                  StudentLevel? Level = null,
                                  StudentStatus? Status = null
                                  ) : IRequest<Result<IReadOnlyList<StudentDto>>>;
