using MediatR;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Faculties.Commands.DeleteFaculty
{
    public class DeleteFacultyCommandHandler : IRequestHandler<DeleteFacultyCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteFacultyCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(DeleteFacultyCommand request, CancellationToken cancellationToken)
        {
            var faculty = await _unitOfWork.Faculties.GetByIdAsync(request.Id, cancellationToken);
            if (faculty == null)
            {
                return Result.Failure($"Faculty with Id {request.Id} not found.");
            }

            var hasDepartments = await _unitOfWork.Faculties.HasDepartmentsAsync(request.Id, cancellationToken);
            if (hasDepartments)
            {
                return Result.Failure($"Cannot delete faculty with Id {request.Id} because it has associated departments.");
            }

            _unitOfWork.Faculties.Delete(faculty);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
