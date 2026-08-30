using FluentValidation;

namespace University.Application.Features.Enrollment.Commands.DropEnrollment;

public class DropEnrollmentCommandValidator : AbstractValidator<DropEnrollmentCommand>
{
    public DropEnrollmentCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("Invalid Student ID.");

        RuleFor(x => x.CourseId)
            .GreaterThan(0).WithMessage("Invalid Course ID.");

        RuleFor(x => x.SemesterId)
            .GreaterThan(0).WithMessage("Invalid Semester ID.");
    }
}
