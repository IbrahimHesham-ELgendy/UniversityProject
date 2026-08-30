using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using University.Application.DTOs.Professor;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Identity;
using University.Core.Interfaces;

namespace University.Application.Features.Professors.Commands.CreateProfessor
{
    public class CreateProfessorCommandHandler : IRequestHandler<CreateProfessorCommand, Result<ProfessorDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        public CreateProfessorCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }
        public async Task<Result<ProfessorDto>> Handle(CreateProfessorCommand request, CancellationToken cancellationToken)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(request.DepartmentId, cancellationToken);
            if (department is null)
            {
                return Result.Failure<ProfessorDto>($"Department with ID {request.DepartmentId} not found.");
            }

            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser is not null)
            {
                return Result.Failure<ProfessorDto>($"Email '{request.Email}' is already registered.");
            }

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
                var errors = string.Join(", ",
                    createUserResult.Errors.Select(e => e.Description));
                return Result.Failure<ProfessorDto>($"Failed to create user account: {errors}");
            }

            await _userManager.AddToRoleAsync(user, "Professor");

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

            var created = await _unitOfWork.Professors
            .GetByIdWithDetailsAsync(professor.Id, cancellationToken);

            return Result.Success(_mapper.Map<ProfessorDto>(created!));
        }
    }
}