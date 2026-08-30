using FluentValidation;

namespace University.Application.Features.Faculties.Commands.UpdateFaculty
{
    public class UpdateFacultyCommandValidator : AbstractValidator<UpdateFacultyCommand>
    {
        public UpdateFacultyCommandValidator()
        {
            RuleFor(x => x.Id)
                        .GreaterThan(0).WithMessage("Faculty ID must be greater than 0.");

            RuleFor(x => x.Name)
                        .NotEmpty().WithMessage("Faculty name is required.")
                        .MaximumLength(100).WithMessage("Faculty name must not exceed 100 characters.");

            RuleFor(x => x.Dean)
                        .NotEmpty().WithMessage("Dean name is required.")
                        .MaximumLength(100).WithMessage("Dean name must not exceed 100 characters.");

            RuleFor(x => x.Description)
                        .MaximumLength(500).WithMessage("Description must not exceed 500 characters.")
                        .When(x => x.Description is null);
        }
    }
}
