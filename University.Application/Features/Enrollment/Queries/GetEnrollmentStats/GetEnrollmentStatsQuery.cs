using MediatR;
using University.Application.DTOs.Enrollment;
using University.Core.Common;

namespace University.Application.Features.Enrollment.Queries.GetEnrollmentStats;

public record GetEnrollmentStatsQuery(int SemesterId)
    : IRequest<Result<EnrollmentStatsDto>>;
