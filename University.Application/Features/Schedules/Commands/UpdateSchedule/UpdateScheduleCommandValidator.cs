using FluentValidation;

namespace University.Application.Features.Schedules.Commands.UpdateSchedule;

public class UpdateScheduleCommandValidator : AbstractValidator<UpdateScheduleCommand>
{
    public UpdateScheduleCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Schedule ID.");

        RuleFor(x => x.CourseId)
            .GreaterThan(0).WithMessage("Invalid Course ID.");

        RuleFor(x => x.ProfessorId)
            .GreaterThan(0).WithMessage("Invalid Professor ID.");

        RuleFor(x => x.ClassroomId)
            .GreaterThan(0).WithMessage("Invalid Classroom ID.");

        RuleFor(x => x.Day)
            .IsInEnum().WithMessage("Invalid day of week.")
            .Must(d => d != DayOfWeek.Friday && d != DayOfWeek.Saturday)
            .WithMessage("Lectures cannot be scheduled on Friday or Saturday.");

        RuleFor(x => x.StartTime)
            .Must(t => t >= new TimeOnly(8, 0))
            .WithMessage("Lectures cannot start before 8:00 AM.")
            .Must(t => t <= new TimeOnly(20, 0))
            .WithMessage("Lectures cannot start after 8:00 PM.");

        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime)
            .WithMessage("End time must be after start time.")
            .Must(t => t <= new TimeOnly(22, 0))
            .WithMessage("Lectures must end by 10:00 PM.");

        RuleFor(x => x)
            .Must(x => (x.EndTime - x.StartTime).TotalMinutes >= 45)
            .WithMessage("Lecture duration must be at least 45 minutes.")
            .Must(x => (x.EndTime - x.StartTime).TotalHours <= 4)
            .WithMessage("Lecture duration cannot exceed 4 hours.");
    }
}
