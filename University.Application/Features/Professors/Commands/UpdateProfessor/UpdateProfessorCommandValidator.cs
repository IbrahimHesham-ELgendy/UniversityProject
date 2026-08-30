using FluentValidation;

namespace University.Application.Features.Professors.Commands.UpdateProfessor
{
    public class UpdateProfessorCommandValidator : AbstractValidator<UpdateProfessorCommand>
    {
        public UpdateProfessorCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid Professor ID.");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(50).WithMessage("First name must not exceed 50 characters.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(50).WithMessage("Last name must not exceed 50 characters.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^01[0125][0-9]{8}$").WithMessage("Invalid Egyptian phone number.");

            RuleFor(x => x.Address)
                .MaximumLength(200).WithMessage("Address must not exceed 200 characters.")
                .When(x => x.Address is not null);

            RuleFor(x => x.Specialization)
                .NotEmpty().WithMessage("Specialization is required.")
                .MaximumLength(100).WithMessage("Specialization must not exceed 100 characters.");

            RuleFor(x => x.Salary)
                .InclusiveBetween(1000, 100000)
                .WithMessage("Salary must be between 1,000 and 100,000.");

            RuleFor(x => x.Rank)
                .IsInEnum().WithMessage("Invalid professor rank.");

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0).WithMessage("Invalid Department ID.");
        }
    }
}
