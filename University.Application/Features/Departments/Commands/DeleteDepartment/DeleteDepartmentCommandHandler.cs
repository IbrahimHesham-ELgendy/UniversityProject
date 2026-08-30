using MediatR;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Departments.Commands.DeleteDepartment
{
    public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteDepartmentCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(request.Id, cancellationToken);
            if (department == null)
            {
                return Result.Failure($"Department with Id {request.Id} not found.");
            }

            var hasStudents = await _unitOfWork.Departments.HasStudentsAsync(request.Id, cancellationToken);
            if (hasStudents)
            {
                return Result.Failure($"Cannot delete department with Id {request.Id} because it has associated students.");
            }

            var hasprofessors = await _unitOfWork.Departments.HasProfessorsAsync(request.Id, cancellationToken);
            if (hasprofessors)
            {
                return Result.Failure($"Cannot delete department with Id {request.Id} because it has associated professors.");
            }

            var hasCourses = await _unitOfWork.Departments.HasCoursesAsync(request.Id, cancellationToken);
            if (hasCourses)
            {
                return Result.Failure($"Cannot delete department with Id {request.Id} because it has associated courses.");
            }

            department.IsDeleted = true;
            department.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Departments.Update(department);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
