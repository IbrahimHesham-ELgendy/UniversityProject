using MediatR;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Classrooms.Commands.DeleteClassroom
{
    public class DeleteClassroomCommandHandler : IRequestHandler<DeleteClassroomCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteClassroomCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(DeleteClassroomCommand request, CancellationToken cancellationToken)
        {
            var classroom = await _unitOfWork.Classrooms.GetByIdAsync(request.Id);
            if (classroom == null)
            {
                return Result.Failure($"Classroom with ID {request.Id} not found.");
            }

            var hasFutureSchedules = await _unitOfWork.Classrooms.HasFutureSchedulesAsync(request.Id, cancellationToken);
            if (hasFutureSchedules)
            {
                return Result.Failure("Cannot delete classroom that has upcoming scheduled lectures.");
            }

            classroom.IsDeleted = true;
            classroom.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Classrooms.Update(classroom);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
