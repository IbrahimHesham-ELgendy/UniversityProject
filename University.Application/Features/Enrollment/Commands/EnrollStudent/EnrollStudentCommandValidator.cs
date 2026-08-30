using FluentValidation;

namespace University.Application.Features.Enrollment.Commands.EnrollStudent;

public class EnrollStudentCommandValidator : AbstractValidator<EnrollStudentCommand>
{
    public EnrollStudentCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("Invalid Student ID.");

        RuleFor(x => x.CourseId)
            .GreaterThan(0).WithMessage("Invalid Course ID.");

        RuleFor(x => x.SemesterId)
            .GreaterThan(0).WithMessage("Invalid Semester ID.");
    }
}
