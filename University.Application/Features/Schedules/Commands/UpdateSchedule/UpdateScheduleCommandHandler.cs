using AutoMapper;
using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Schedules.Commands.UpdateSchedule;

public class UpdateScheduleCommandHandler : IRequestHandler<UpdateScheduleCommand, Result<ScheduleDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateScheduleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ScheduleDto>> Handle(UpdateScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await _unitOfWork.Schedules.GetByIdWithDetailsAsync(request.Id, cancellationToken);
        if (schedule is null)
            return Result.Failure<ScheduleDto>($"Schedule with ID {request.Id} not found.");

        var course = await _unitOfWork.Courses.GetByIdWithDetailsAsync(request.CourseId, cancellationToken);
        if (course is null)
            return Result.Failure<ScheduleDto>($"Course with ID {request.CourseId} not found.");

        var professor = await _unitOfWork.Professors.GetByIdAsync(request.ProfessorId, cancellationToken);
        if (professor is null)
            return Result.Failure<ScheduleDto>($"Professor with ID {request.ProfessorId} not found.");

        var classroom = await _unitOfWork.Classrooms.GetByIdAsync(request.ClassroomId, cancellationToken);
        if (classroom is null)
            return Result.Failure<ScheduleDto>($"Classroom with ID {request.ClassroomId} not found.");

        if (!professor.IsActive)
            return Result.Failure<ScheduleDto>("Cannot assign schedule to an inactive professor.");

        var isSameProfessor = schedule.ProfessorId == request.ProfessorId;
        var isSameCourse = schedule.CourseId == request.CourseId;

        if (!isSameProfessor || !isSameCourse)
        {
            var professorCourseCount = await _unitOfWork.Professors
                .GetCourseCountForSemesterAsync(
                    request.ProfessorId, course.SemesterId, cancellationToken);

            var adjustedCount = (isSameProfessor && isSameCourse)
                ? professorCourseCount - 1
                : professorCourseCount;

            if (adjustedCount >= 4)
                return Result.Failure<ScheduleDto>(
                    "Professor already has the maximum of 4 courses in this semester.");
        }

        // Business Rule => Professor Conflict (exclude current schedule).
        var professorHasConflict = await _unitOfWork.Professors.HasScheduleConflictAsync(request.ProfessorId,
                                                                                         request.Day,
                                                                                         request.StartTime,
                                                                                         request.EndTime,
                                                                                         excludeScheduleId: request.Id,
                                                                                         cancellationToken: cancellationToken);
        if (professorHasConflict)
            return Result.Failure<ScheduleDto>($"Professor already has a lecture on {request.Day} " +
                                               $"between {request.StartTime} and {request.EndTime}.");

        // Business Rule => Classroom Conflict (exclude current schedule).
        var classroomHasConflict = await _unitOfWork.Classrooms.HasConflictAsync(request.ClassroomId,
                                                                                 request.Day,
                                                                                 request.StartTime,
                                                                                 request.EndTime,
                                                                                 excludeScheduleId: request.Id,
                                                                                 cancellationToken: cancellationToken);
        if (classroomHasConflict)
            return Result.Failure<ScheduleDto>(
                $"Classroom '{classroom.Building} - Room {classroom.RoomNumber}' " +
                $"is already booked on {request.Day} " +
                $"between {request.StartTime} and {request.EndTime}.");

        // Business Rule => Classroom Capacity.
        if (classroom.Capacity < course.Capacity)
            return Result.Failure<ScheduleDto>(
                $"Classroom capacity ({classroom.Capacity}) is less than " +
                $"course capacity ({course.Capacity}).");

        // Update.
        schedule.CourseId = request.CourseId;
        schedule.ProfessorId = request.ProfessorId;
        schedule.ClassroomId = request.ClassroomId;
        schedule.Day = request.Day;
        schedule.StartTime = request.StartTime;
        schedule.EndTime = request.EndTime;
        schedule.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Schedules.Update(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _unitOfWork.Schedules.GetByIdWithDetailsAsync(schedule.Id, cancellationToken);

        return Result.Success(_mapper.Map<ScheduleDto>(updated!));
    }
}
