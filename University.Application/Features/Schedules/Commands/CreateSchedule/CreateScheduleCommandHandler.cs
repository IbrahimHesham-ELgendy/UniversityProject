using AutoMapper;
using MediatR;
using University.Application.DTOs.Schedule;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Interfaces;

namespace University.Application.Features.Schedules.Commands.CreateSchedule;

public class CreateScheduleCommandHandler : IRequestHandler<CreateScheduleCommand, Result<ScheduleDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateScheduleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ScheduleDto>> Handle(CreateScheduleCommand request, CancellationToken cancellationToken)
    {
        var course = await _unitOfWork.Courses.GetByIdWithDetailsAsync(request.CourseId, cancellationToken);
        if (course is null)
            return Result.Failure<ScheduleDto>($"Course with ID {request.CourseId} not found.");

        var professor = await _unitOfWork.Professors.GetByIdAsync(request.ProfessorId, cancellationToken);
        if (professor is null)
            return Result.Failure<ScheduleDto>($"Professor with ID {request.ProfessorId} not found.");

        var classroom = await _unitOfWork.Classrooms.GetByIdAsync(request.ClassroomId, cancellationToken);
        if (classroom is null)
            return Result.Failure<ScheduleDto>($"Classroom with ID {request.ClassroomId} not found.");

        // Business Rule => Professor Active Check.
        if (!professor.IsActive)
            return Result.Failure<ScheduleDto>("Cannot assign schedule to an inactive professor.");

        // Business Rule => Professor Max Courses Per Semester (4 Courses).
        var professorCourseCount = await _unitOfWork.Professors.GetCourseCountForSemesterAsync(request.ProfessorId, course.SemesterId, cancellationToken);
        if (professorCourseCount >= 4)
            return Result.Failure<ScheduleDto>($"Professor already has the maximum of 4 courses " +
                                               $"in this semester.");

        // Business Rule => Professor Schedule Conflict Check.
        var professorHasConflict = await _unitOfWork.Professors.HasScheduleConflictAsync(request.ProfessorId,
                                                                                         request.Day,
                                                                                         request.StartTime,
                                                                                         request.EndTime,
                                                                                         cancellationToken: cancellationToken);
        if (professorHasConflict)
            return Result.Failure<ScheduleDto>($"Professor already has a lecture on {request.Day} " +
                                               $"between {request.StartTime} and {request.EndTime}.");

        // Business Rule => Classroom Schedule Conflict Check.
        var classroomHasConflict = await _unitOfWork.Classrooms.HasConflictAsync(request.ClassroomId,
                                                                                 request.Day,
                                                                                 request.StartTime,
                                                                                 request.EndTime,
                                                                                 cancellationToken: cancellationToken);
        if (classroomHasConflict)
            return Result.Failure<ScheduleDto>($"Classroom '{classroom.Building} - Room {classroom.RoomNumber}' " +
                                               $"is already booked on {request.Day} " +
                                               $"between {request.StartTime} and {request.EndTime}.");

        // Business Rule => Classroom Capacity Check.
        if (classroom.Capacity < course.Capacity)
            return Result.Failure<ScheduleDto>($"Classroom capacity ({classroom.Capacity}) is less than " +
                                               $"course capacity ({course.Capacity}). " +
                                               $"Please choose a larger classroom.");

        // Business Rule => Course Schedule Conflict Check (Same Course, Same Day, Overlapping Time).
        var courseSchedules = await _unitOfWork.Schedules.GetByCourseIdAsync(request.CourseId, cancellationToken);
        var courseHasSameDaySchedule = courseSchedules.Any(s => s.Day == request.Day &&
                                                           s.StartTime < request.EndTime &&
                                                           request.StartTime < s.EndTime);
        if (courseHasSameDaySchedule)
            return Result.Failure<ScheduleDto>($"Course already has a scheduled lecture on {request.Day} " +
                                               $"that overlaps with the requested time.");

        // Business Rule => Professor Belongs to Same Department as Course (Warning Only).
        if (professor.DepartmentId != course.DepartmentId)
            return Result.Failure<ScheduleDto>("Professor does not belong to the same department as the course. " +
                                               "Cross-department assignment requires special approval.");

        // Create Schedule.
        var schedule = new Schedule
        {
            CourseId = request.CourseId,
            ProfessorId = request.ProfessorId,
            ClassroomId = request.ClassroomId,
            Day = request.Day,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Schedules.AddAsync(schedule, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await _unitOfWork.Schedules.GetByIdWithDetailsAsync(schedule.Id, cancellationToken);

        return Result.Success(_mapper.Map<ScheduleDto>(created!));
    }
}
