using MediatR;
using University.Application.DTOs.Enrollment;
using University.Core.Common;

namespace University.Application.Features.Enrollment.Commands.AssignGrade;

public record AssignGradeCommand(
    int StudentId,
    int CourseId,
    int SemesterId,
    decimal Grade
) : IRequest<Result<EnrollmentDto>>;
