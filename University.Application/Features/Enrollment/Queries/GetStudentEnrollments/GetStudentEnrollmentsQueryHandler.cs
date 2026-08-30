using AutoMapper;
using MediatR;
using University.Application.DTOs.Enrollment;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Enrollment.Queries.GetStudentEnrollments;

public class GetStudentEnrollmentsQueryHandler : IRequestHandler<GetStudentEnrollmentsQuery, Result<IReadOnlyList<EnrollmentDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetStudentEnrollmentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<EnrollmentDto>>> Handle(GetStudentEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Students
            .GetByIdAsync(request.StudentId, cancellationToken);

        if (student is null)
            return Result.Failure<IReadOnlyList<EnrollmentDto>>(
                $"Student with ID {request.StudentId} not found.");

        IReadOnlyList<University.Core.Entities.Enrollment> enrollments;

        if (request.SemesterId.HasValue)
        {
            enrollments = await _unitOfWork.Enrollments
                .GetByStudentAndSemesterAsync(
                    request.StudentId,
                    request.SemesterId.Value,
                    cancellationToken);
        }
        else
        {
            enrollments = await _unitOfWork.Enrollments
                .GetByStudentIdAsync(request.StudentId, cancellationToken);
        }

        if (request.Status.HasValue)
            enrollments = enrollments
                .Where(e => e.Status == request.Status.Value)
                .ToList()
                .AsReadOnly();

        return Result.Success(_mapper.Map<IReadOnlyList<EnrollmentDto>>(enrollments));
    }
}
