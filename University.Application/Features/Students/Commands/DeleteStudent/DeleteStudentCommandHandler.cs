// University.Application/Features/Students/Commands/DeleteStudent/DeleteStudentCommandHandler.cs
using MediatR;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Students.Commands.DeleteStudent;

public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteStudentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(request.Id, cancellationToken);

        if (student is null)
            return Result.Failure($"Student with ID {request.Id} not found.");

        // Business Rule => Cannot delete if has any Enrollments (history).
        var hasEnrollments = await _unitOfWork.Students.HasActiveEnrollmentsAsync(request.Id, cancellationToken);
        if (hasEnrollments)
            return Result.Failure("Cannot delete student with enrollment history. " +
                                 "Deactivate the student instead.");

        // Soft Delete
        student.IsDeleted = true;
        student.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Students.Update(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
