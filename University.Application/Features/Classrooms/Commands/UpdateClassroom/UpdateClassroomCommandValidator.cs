using FluentValidation;

namespace University.Application.Features.Classrooms.Commands.UpdateClassroom
{
    public class UpdateClassroomCommandValidator : AbstractValidator<UpdateClassroomCommand>
    {
        public UpdateClassroomCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid Classroom ID.");

            RuleFor(x => x.Building)
                .NotEmpty().WithMessage("Building name is required.")
                .MaximumLength(50).WithMessage("Building name must not exceed 50 characters.");

            RuleFor(x => x.Floor)
                .InclusiveBetween(0, 20).WithMessage("Floor must be between 0 and 20.");

            RuleFor(x => x.RoomNumber)
                .NotEmpty().WithMessage("Room number is required.")
                .MaximumLength(10).WithMessage("Room number must not exceed 10 characters.");

            RuleFor(x => x.Capacity)
                .InclusiveBetween(10, 500).WithMessage("Capacity must be between 10 and 500.");
        }
    }
}
