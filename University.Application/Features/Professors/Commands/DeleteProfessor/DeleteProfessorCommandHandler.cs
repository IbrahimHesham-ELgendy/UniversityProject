using MediatR;
using Microsoft.AspNetCore.Identity;
using University.Core.Common;
using University.Core.Identity;
using University.Core.Interfaces;

namespace University.Application.Features.Professors.Commands.DeleteProfessor
{
    public class DeleteProfessorCommandHandler : IRequestHandler<DeleteProfessorCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        public DeleteProfessorCommandHandler(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }
        public async Task<Result> Handle(DeleteProfessorCommand request, CancellationToken cancellationToken)
        {
            var professor = await _unitOfWork.Professors.GetByIdAsync(request.Id, cancellationToken);
            if (professor is null)
            {
                return Result.Failure($"Professor with ID {request.Id} not found.");
            }

            var hasFutureSchedules = await _unitOfWork.Professors.HasFutureSchedulesAsync(request.Id, cancellationToken);
            if (hasFutureSchedules)
            {
                return Result.Failure("Cannot delete professor with upcoming scheduled lectures.");
            }

            professor.IsDeleted = true;
            professor.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Professors.Update(professor);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
