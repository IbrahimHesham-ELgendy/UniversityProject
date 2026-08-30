using MediatR;
using University.Core.Common;

namespace University.Application.Features.Enrollment.Commands.DropEnrollment;

public record DropEnrollmentCommand(
    int StudentId,
    int CourseId,
    int SemesterId
) : IRequest<Result>;
