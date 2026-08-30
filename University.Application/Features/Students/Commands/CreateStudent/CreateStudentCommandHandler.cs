using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Enums;
using University.Core.Identity;
using University.Core.Interfaces;

namespace University.Application.Features.Students.Commands.CreateStudent;

public class CreateStudentCommandHandler
    : IRequestHandler<CreateStudentCommand, Result<StudentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;

    public CreateStudentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _userManager = userManager;
    }

    public async Task<Result<StudentDto>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        // Business Rule => Department must exist.
        var department = await _unitOfWork.Departments.GetByIdAsync(request.DepartmentId, cancellationToken);

        if (department is null)
            return Result.Failure<StudentDto>(
                $"Department with ID {request.DepartmentId} not found.");

        // Business Rule => NationalId must be unique.
        var nationalIdExists = await _unitOfWork.Students
            .GetByNationalIdAsync(request.NationalId, cancellationToken);

        if (nationalIdExists is not null)
            return Result.Failure<StudentDto>(
                $"A student with National ID '{request.NationalId}' already exists.");

        // Business Rule => Email must be unique.
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return Result.Failure<StudentDto>(
                $"Email '{request.Email}' is already registered.");

        // Create ApplicationUser
        var user = new ApplicationUser
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserName = request.Email,
            PhoneNumber = request.PhoneNumber,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Address = request.Address,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createUserResult = await _userManager.CreateAsync(user, request.Password);
        if (!createUserResult.Succeeded)
        {
            return Result.Failure<StudentDto>($"Failed to create user account: {string.Join(", ", createUserResult.Errors)}");
        }

        // Assign Student Role
        await _userManager.AddToRoleAsync(user, "Student");

        // Create Student
        var student = new Student
        {
            NationalId = request.NationalId,
            Level = request.Level,
            Status = StudentStatus.Active,
            GPA = 0.0m,
            EnrollmentDate = request.EnrollmentDate,
            DepartmentId = request.DepartmentId,
            ApplicationUserId = user.Id,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Students.AddAsync(student, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var studentCreated = await _unitOfWork.Students.GetByIdWithDetailsAsync(student.Id, cancellationToken);

        return Result.Success(_mapper.Map<StudentDto>(studentCreated!));
    }
}
