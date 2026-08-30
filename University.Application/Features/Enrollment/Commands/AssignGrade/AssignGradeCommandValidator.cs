using FluentValidation;

namespace University.Application.Features.Enrollment.Commands.AssignGrade;

public class AssignGradeCommandValidator : AbstractValidator<AssignGradeCommand>
{
    public AssignGradeCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("Invalid Student ID.");

        RuleFor(x => x.CourseId)
            .GreaterThan(0).WithMessage("Invalid Course ID.");

        RuleFor(x => x.SemesterId)
            .GreaterThan(0).WithMessage("Invalid Semester ID.");

        RuleFor(x => x.Grade)
            .InclusiveBetween(0, 100)
            .WithMessage("Grade must be between 0 and 100.");
    }
}
