using MediatR;
using University.Application.DTOs.Enrollment;
using University.Core.Common;
using University.Core.Enums;

namespace University.Application.Features.Enrollment.Queries.GetStudentEnrollments;

public record GetStudentEnrollmentsQuery(
    int StudentId,
    int? SemesterId = null,
    EnrollmentStatus? Status = null
) : IRequest<Result<IReadOnlyList<EnrollmentDto>>>;
