using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using University.Application.DTOs.Authentication;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Identity;
using University.Core.Interfaces;

namespace University.Application.Features.Authentication.Commands.RegisterProfessor;

public class RegisterProfessorCommandHandler
    : IRequestHandler<RegisterProfessorCommand, Result<AuthResponseDto>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly JwtSettings _jwtSettings;

    public RegisterProfessorCommandHandler(
        UserManager<ApplicationUser> userManager,
        IJwtTokenGenerator jwtTokenGenerator,
        IUnitOfWork unitOfWork,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _unitOfWork = unitOfWork;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<Result<AuthResponseDto>> Handle(
        RegisterProfessorCommand request, CancellationToken cancellationToken)
    {
        // Business Rule => Department must exist.
        var department = await _unitOfWork.Departments
            .GetByIdAsync(request.DepartmentId, cancellationToken);

        if (department is null)
            return Result.Failure<AuthResponseDto>(
                $"Department with ID {request.DepartmentId} not found.");

        // Business Rule => Email must be unique.
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return Result.Failure<AuthResponseDto>(
                $"Email '{request.Email}' is already registered.");

        // ── Transaction ───────────────────────────────────────────────────────
        await using var transaction = await _unitOfWork
            .BeginTransactionAsync(cancellationToken);

        try
        {
            // Create ApplicationUser.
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

            var createResult = await _userManager.CreateAsync(user, request.Password);
            if (!createResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                var errors = string.Join(", ",
                    createResult.Errors.Select(e => e.Description));
                return Result.Failure<AuthResponseDto>(
                    $"Failed to create account: {errors}");
            }

            // Assign Role.
            var roleResult = await _userManager.AddToRoleAsync(user, "Professor");
            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Failure<AuthResponseDto>(
                    "Failed to assign professor role.");
            }

            // Create Professor Entity.
            var professor = new Professor
            {
                Specialization = request.Specialization,
                Salary = request.Salary,
                HireDate = request.HireDate,
                Rank = request.Rank,
                IsActive = true,
                DepartmentId = request.DepartmentId,
                ApplicationUserId = user.Id,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Professors.AddAsync(professor, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Commit.
            await transaction.CommitAsync(cancellationToken);

            // Generate Token.
            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtTokenGenerator.GenerateToken(user, roles);

            return Result.Success(new AuthResponseDto
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.DurationInDays),
                UserId = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email!,
                Roles = roles
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure<AuthResponseDto>(
                $"An error occurred during registration: {ex.Message}");
        }
    }
}
