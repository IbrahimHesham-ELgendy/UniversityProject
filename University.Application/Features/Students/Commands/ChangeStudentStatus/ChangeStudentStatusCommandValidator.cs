using FluentValidation;

namespace University.Application.Features.Students.Commands.ChangeStudentStatus;

public class ChangeStudentStatusCommandValidator : AbstractValidator<ChangeStudentStatusCommand>
{
    public ChangeStudentStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Student ID.");

        RuleFor(x => x.NewStatus)
            .IsInEnum().WithMessage("Invalid student status.");
    }
}
