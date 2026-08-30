using AutoMapper;
using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Enums;
using University.Core.Interfaces;

namespace University.Application.Features.Students.Queries.GetStudentTranscript;

public class GetStudentTranscriptQueryHandler : IRequestHandler<GetStudentTranscriptQuery, Result<StudentDetailsDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetStudentTranscriptQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<StudentDetailsDto>> Handle(GetStudentTranscriptQuery request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Students.GetByIdWithDetailsAsync(request.StudentId, cancellationToken);

        if (student is null)
            return Result.Failure<StudentDetailsDto>($"Student with ID {request.StudentId} not found.");

        var studentDto = _mapper.Map<StudentDetailsDto>(student);

        studentDto.TotalCreditHoursCompleted = student.Enrollments
            .Where(e => e.Status == EnrollmentStatus.Completed)
            .Sum(e => e.Course.CreditHours);

        return Result.Success(studentDto);
    }
}
