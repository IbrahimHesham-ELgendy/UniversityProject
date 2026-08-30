using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using University.Application.DTOs.Professor;
using University.Core.Common;
using University.Core.Identity;
using University.Core.Interfaces;

namespace University.Application.Features.Professors.Commands.UpdateProfessor
{
    public class UpdateProfessorCommandHandler : IRequestHandler<UpdateProfessorCommand, Result<ProfessorDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        public UpdateProfessorCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }
        public async Task<Result<ProfessorDto>> Handle(UpdateProfessorCommand request, CancellationToken cancellationToken)
        {
            var professor = await _unitOfWork.Professors.GetByIdWithDetailsAsync(request.Id, cancellationToken);
            if (professor is null)
            {
                return Result.Failure<ProfessorDto>($"Professor with ID {request.Id} not found.");
            }

            var department = await _unitOfWork.Departments.GetByIdAsync(request.DepartmentId, cancellationToken);
            if (department is null)
            {
                return Result.Failure<ProfessorDto>($"Department with ID {request.DepartmentId} not found.");
            }

            var user = await _userManager.FindByIdAsync(professor.ApplicationUserId);
            if (user is null)
            {
                return Result.Failure<ProfessorDto>("Associated user account not found.");
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.PhoneNumber = request.PhoneNumber;
            user.Address = request.Address;
            user.UpdatedAt = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);

            professor.Specialization = request.Specialization;
            professor.Salary = request.Salary;
            professor.Rank = request.Rank;
            professor.DepartmentId = request.DepartmentId;
            professor.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Professors.Update(professor);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var updated = await _unitOfWork.Professors.GetByIdWithDetailsAsync(professor.Id, cancellationToken);

            return Result.Success(_mapper.Map<ProfessorDto>(updated!));

        }
    }
}