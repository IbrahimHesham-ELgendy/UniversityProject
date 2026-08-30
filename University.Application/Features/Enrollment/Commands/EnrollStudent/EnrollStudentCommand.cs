using MediatR;
using University.Application.DTOs.Enrollment;
using University.Core.Common;

namespace University.Application.Features.Enrollment.Commands.EnrollStudent;

public record EnrollStudentCommand(
    int StudentId,
    int CourseId,
    int SemesterId
) : IRequest<Result<EnrollmentDto>>;
