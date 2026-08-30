using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Identity;
using University.Core.Interfaces;

namespace University.Application.Features.Students.Commands.UpdateStudent;

public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, Result<StudentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;

    public UpdateStudentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _userManager = userManager;
    }

    public async Task<Result<StudentDto>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Students.GetByIdWithDetailsAsync(request.Id, cancellationToken);
        if (student is null)
            return Result.Failure<StudentDto>(
                $"Student with ID {request.Id} not found.");

        // Business Rule => Department must exist.
        var department = await _unitOfWork.Departments.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department is null)
            return Result.Failure<StudentDto>(
                $"Department with ID {request.DepartmentId} not found.");

        // Business Rule => Cannot change Level to lower than current.
        if (request.Level < student.Level)
            return Result.Failure<StudentDto>(
                "Cannot downgrade student level.");

        // Update ApplicationUser
        var user = await _userManager.FindByIdAsync(student.ApplicationUserId);
        if (user is null)
            return Result.Failure<StudentDto>(
                "Associated user account not found.");

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.PhoneNumber = request.PhoneNumber;
        user.Address = request.Address;
        user.UpdatedAt = DateTime.UtcNow;

        await _userManager.UpdateAsync(user);

        // Update Student
        student.Level = request.Level;
        student.DepartmentId = request.DepartmentId;
        student.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Students.Update(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _unitOfWork.Students.GetByIdWithDetailsAsync(student.Id, cancellationToken);

        return Result.Success(_mapper.Map<StudentDto>(updated!));
    }
}
