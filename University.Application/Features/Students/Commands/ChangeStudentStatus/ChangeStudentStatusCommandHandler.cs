using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Enums;
using University.Core.Identity;
using University.Core.Interfaces;

namespace University.Application.Features.Students.Commands.ChangeStudentStatus;

public class ChangeStudentStatusCommandHandler : IRequestHandler<ChangeStudentStatusCommand, Result<StudentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;

    public ChangeStudentStatusCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _userManager = userManager;
    }

    public async Task<Result<StudentDto>> Handle(ChangeStudentStatusCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(request.Id, cancellationToken);
        if (student is null)
            return Result.Failure<StudentDto>($"Student with ID {request.Id} not found.");

        if (student.Status == request.NewStatus)
            return Result.Failure<StudentDto>($"Student is already {request.NewStatus}.");

        // Business Rule => Graduated student cannot be changed back to Active.
        if (student.Status == StudentStatus.Graduated)
            return Result.Failure<StudentDto>("Cannot change status of a graduated student.");

        // Business Rule => Cannot suspend student with active enrollments.
        if (request.NewStatus == StudentStatus.Suspended)
        {
            var hasActiveEnrollments = await _unitOfWork.Students.HasActiveEnrollmentsAsync(request.Id, cancellationToken);

            if (hasActiveEnrollments)
                return Result.Failure<StudentDto>("Cannot suspend student with active course enrollments. " +
                    "Drop all enrollments first.");
        }

        student.Status = request.NewStatus;
        student.UpdatedAt = DateTime.UtcNow;

        // Deactivate user account if Suspended or Withdrawn
        if (request.NewStatus is StudentStatus.Suspended or StudentStatus.Withdrawn)
        {
            var user = await _userManager.FindByIdAsync(student.ApplicationUserId);
            if (user is not null)
            {
                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
            }
        }
        else if (request.NewStatus == StudentStatus.Active)
        {
            var user = await _userManager.FindByIdAsync(student.ApplicationUserId);
            if (user is not null)
            {
                user.IsActive = true;
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
            }
        }

        _unitOfWork.Students.Update(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _unitOfWork.Students.GetByIdWithDetailsAsync(student.Id, cancellationToken);

        return Result.Success(_mapper.Map<StudentDto>(updated!));
    }
}
