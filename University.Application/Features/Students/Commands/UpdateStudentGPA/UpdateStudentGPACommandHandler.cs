using AutoMapper;
using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Enums;
using University.Core.Interfaces;

namespace University.Application.Features.Students.Commands.UpdateStudentGPA;

public class UpdateStudentGPACommandHandler
    : IRequestHandler<UpdateStudentGPACommand, Result<StudentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateStudentGPACommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<StudentDto>> Handle(UpdateStudentGPACommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(request.StudentId, cancellationToken);

        if (student is null)
            return Result.Failure<StudentDto>($"Student with ID {request.StudentId} not found.");

        // جيب كل الـ Completed Enrollments للطالب
        var completedEnrollments = await _unitOfWork.Enrollments.GetByStudentIdAsync(request.StudentId, cancellationToken);

        var graded = completedEnrollments
            .Where(e => e.Status == EnrollmentStatus.Completed && e.Grade.HasValue)
            .ToList();

        if (!graded.Any())
            return Result.Failure<StudentDto>("No completed graded courses found to calculate GPA.");

        // حساب الـ GPA = مجموع (Grade * CreditHours) / مجموع CreditHours.
        var totalWeightedGrade = graded.Sum(e => e.Grade!.Value * e.Course.CreditHours);
        var totalCreditHours = graded.Sum(e => e.Course.CreditHours);
        var gpa = totalWeightedGrade / totalCreditHours;

        // Convert from percentage (0-100) to GPA scale (0.0-4.0).
        student.GPA = Math.Round(gpa / 25, 2);
        student.UpdatedAt = DateTime.UtcNow;

        // Business Rule => GPA < 1.0 → Status = Probation (Suspended).
        if (student.GPA < 1.0m)
            student.Status = StudentStatus.Suspended;

        _unitOfWork.Students.Update(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _unitOfWork.Students.GetByIdWithDetailsAsync(student.Id, cancellationToken);

        return Result.Success(_mapper.Map<StudentDto>(updated!));
    }
}
