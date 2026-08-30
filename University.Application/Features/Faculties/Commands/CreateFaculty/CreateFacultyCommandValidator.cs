using FluentValidation;

namespace University.Application.Features.Faculties.Commands.CreateFaculty
{
    public class CreateFacultyCommandValidator : AbstractValidator<CreateFacultyCommand>
    {
        public CreateFacultyCommandValidator()
        {
            RuleFor(x => x.Name)
                        .NotEmpty().WithMessage("Faculty name is required.")
                        .MaximumLength(100).WithMessage("Faculty name must not exceed 100 characters.");

            RuleFor(x => x.Dean)
                        .NotEmpty().WithMessage("Dean name is required.")
                        .MaximumLength(100).WithMessage("Dean name must not exceed 100 characters.");

            RuleFor(x => x.Description)
                        .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
                        .When(x => x.Description is not null);
        }
    }
}
