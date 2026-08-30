using MediatR;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Schedules.Commands.DeleteSchedule;

public class DeleteScheduleCommandHandler : IRequestHandler<DeleteScheduleCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteScheduleCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await _unitOfWork.Schedules.GetByIdWithDetailsAsync(request.Id, cancellationToken);
        if (schedule is null)
            return Result.Failure($"Schedule with ID {request.Id} not found.");

        // Business Rule => Cannot delete schedule of an active semester.
        var enrolledCount = await _unitOfWork.Courses.GetEnrolledCountAsync(schedule.CourseId,
                                                                            schedule.Course.SemesterId,
                                                                            cancellationToken);
        if (enrolledCount > 0)
            return Result.Failure($"Cannot delete schedule for a course that has " +
                                  $"{enrolledCount} enrolled students. " +
                                  $"Drop all enrollments first.");

        schedule.IsDeleted = true;
        schedule.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Schedules.Update(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
