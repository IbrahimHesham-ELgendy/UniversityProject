using MediatR;
using Microsoft.AspNetCore.Identity;
using University.Core.Common;
using University.Core.Identity;
using University.Core.Interfaces;

namespace University.Application.Features.Professors.Commands.DeactivateProfessor
{
    public class DeactivateProfessorCommandHandler : IRequestHandler<DeactivateProfessorCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        public DeactivateProfessorCommandHandler(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }
        public async Task<Result> Handle(DeactivateProfessorCommand request, CancellationToken cancellationToken)
        {
            var professor = await _unitOfWork.Professors.GetByIdAsync(request.Id, cancellationToken);
            if (professor is null)
            {
                return Result.Failure($"Professor with ID {request.Id} not found.");
            }

            if (!professor.IsActive)
            {
                return Result.Failure("Professor is already inactive.");
            }


            var hasFutureSchedules = await _unitOfWork.Professors.HasFutureSchedulesAsync(request.Id, cancellationToken);
            if (hasFutureSchedules)
            {
                return Result.Failure("Cannot deactivate professor with upcoming scheduled lectures. " +
                                      "Reassign or remove schedules first.");
            }

            professor.IsActive = false;
            professor.UpdatedAt = DateTime.UtcNow;

            var user = await _userManager.FindByIdAsync(professor.ApplicationUserId);
            if (user is not null)
            {
                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
            }

            _unitOfWork.Professors.Update(professor);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
